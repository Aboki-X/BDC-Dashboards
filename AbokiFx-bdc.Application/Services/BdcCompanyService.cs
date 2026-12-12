using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Serilog;

namespace AbokiFx_bdc.Application.Services
{
    public class BdcCompanyService : IBdcCompanyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AbokiFxUser> _userManager;
        private readonly IAuditService _auditService;
        private readonly ILogger _logger;

        public BdcCompanyService(
            IUnitOfWork unitOfWork,
            UserManager<AbokiFxUser> userManager,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _auditService = auditService;
            _logger = Log.ForContext<BdcCompanyService>();
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> GetDashboardStatusAsync(string userId)
        {
            try
            {
                _logger.Information("Fetching dashboard status for user ID: {UserId}", userId);
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.Warning("User not found for dashboard status: {UserId}", userId);
                    return ResponseDto<BdcDashboardStatusDto>.Fail("User not found.", 404);
                }

                if (string.IsNullOrEmpty(user.BdcCompanyId))
                {
                    _logger.Warning("User {UserId} is not associated with any BDC company", userId);
                    return ResponseDto<BdcDashboardStatusDto>.Fail("User is not associated with a BDC company.", 400);
                }

                var company = await _unitOfWork.BdcCompanies.GetWithDetailsAsync(user.BdcCompanyId);
                if (company == null)
                {
                    _logger.Warning("BDC company record not found: {CompanyId}", user.BdcCompanyId);
                    return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company record not found.", 404);
                }

                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "bdc-admin";

                var docs = await _unitOfWork.BdcDocuments.GetByCompanyIdAsync(company.Id);
                var docDtos = docs.Select(d => new BdcDocumentDto
                {
                    Id = d.Id,
                    CompanyId = d.BdcCompanyId,
                    DocumentType = d.DocumentType,
                    DocumentNumber = d.DocumentNumber,
                    DocumentName = d.DocumentName,
                    FileUrl = d.FileUrl,
                    Status = d.Status,
                    RejectionReason = d.RejectionReason,
                    UploadedAt = d.UploadedAt
                }).ToList();

                var pendingRequirements = new List<string>();
                if (string.IsNullOrWhiteSpace(company.Tin))
                    pendingRequirements.Add("TIN (Tax Identification Number)");

                var hasCacDoc = docDtos.Any(d => d.DocumentType == DocumentType.CacCertificate || d.DocumentType == DocumentType.CacStatusReport);
                if (!hasCacDoc || string.IsNullOrWhiteSpace(company.CacRegistrationNumber))
                    pendingRequirements.Add("CAC Document / Registration Number");

                var statusDto = new BdcDashboardStatusDto
                {
                    CompanyId = company.Id,
                    CompanyName = company.CompanyName,
                    Email = company.OfficialEmail,
                    State = company.State,
                    City = company.City,
                    Town = company.Town,
                    Role = role,
                    Tin = company.Tin,
                    CacRegistrationNumber = company.CacRegistrationNumber,
                    RegistrationStatus = company.RegistrationStatus.ToString(),
                    IsRegistrationCompleted = company.IsRegistrationCompleted,
                    PendingRequirements = pendingRequirements,
                    UploadedDocuments = docDtos
                };

                _logger.Information("Dashboard status retrieved successfully for company: {CompanyId}", company.Id);
                return ResponseDto<BdcDashboardStatusDto>.Success(statusDto, "Dashboard status retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while fetching dashboard status for user ID: {UserId}", userId);
                return ResponseDto<BdcDashboardStatusDto>.Fail("An error occurred while fetching dashboard status.", 500);
            }
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> CompleteFullRegistrationAsync(string userId, CompleteFullRegistrationDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.Warning("CompleteFullRegistrationAsync: Missing payload for user ID: {UserId}", userId);
                    return ResponseDto<BdcDashboardStatusDto>.Fail("Registration completion payload is required.", 400);
                }

                _logger.Information("Completing full registration for user ID: {UserId}", userId);
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.Warning("User not found: {UserId}", userId);
                    return ResponseDto<BdcDashboardStatusDto>.Fail("User not found.", 404);
                }

                if (string.IsNullOrEmpty(user.BdcCompanyId))
                {
                    _logger.Warning("User {UserId} is not associated with a BDC company", userId);
                    return ResponseDto<BdcDashboardStatusDto>.Fail("User is not associated with a BDC company.", 400);
                }

                var company = await _unitOfWork.BdcCompanies.GetWithDetailsAsync(user.BdcCompanyId);
                if (company == null)
                {
                    _logger.Warning("BDC company not found for ID: {CompanyId}", user.BdcCompanyId);
                    return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company record not found.", 404);
                }

                // 1. Update company compliance fields
                company.Tin = dto.Tin.Trim();
                company.CacRegistrationNumber = dto.CacRegistrationNumber.Trim();

                // 2. Add or update CAC Document
                var existingCacDoc = await _unitOfWork.BdcDocuments.GetByCompanyAndTypeAsync(company.Id, DocumentType.CacCertificate);
                if (existingCacDoc != null)
                {
                    existingCacDoc.DocumentNumber = dto.CacRegistrationNumber.Trim();
                    existingCacDoc.FileUrl = dto.CacDocumentUrl.Trim();
                    existingCacDoc.DocumentName = dto.CacDocumentFileName ?? "CAC Certificate";
                    existingCacDoc.UploadedAt = DateTime.UtcNow;
                    existingCacDoc.Status = DocumentVerificationStatus.Pending;
                    _unitOfWork.BdcDocuments.Update(existingCacDoc);
                }
                else
                {
                    var cacDocument = new BdcDocument
                    {
                        BdcCompanyId = company.Id,
                        DocumentType = DocumentType.CacCertificate,
                        DocumentNumber = dto.CacRegistrationNumber.Trim(),
                        DocumentName = dto.CacDocumentFileName ?? "CAC Certificate",
                        FileUrl = dto.CacDocumentUrl.Trim(),
                        Status = DocumentVerificationStatus.Pending,
                        UploadedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.BdcDocuments.AddAsync(cacDocument);
                }

                // 3. Add TIN Document if provided
                if (!string.IsNullOrWhiteSpace(dto.TinDocumentUrl))
                {
                    var existingTinDoc = await _unitOfWork.BdcDocuments.GetByCompanyAndTypeAsync(company.Id, DocumentType.TinCertificate);
                    if (existingTinDoc != null)
                    {
                        existingTinDoc.DocumentNumber = dto.Tin.Trim();
                        existingTinDoc.FileUrl = dto.TinDocumentUrl.Trim();
                        existingTinDoc.DocumentName = dto.TinDocumentFileName ?? "TIN Certificate";
                        existingTinDoc.UploadedAt = DateTime.UtcNow;
                        existingTinDoc.Status = DocumentVerificationStatus.Pending;
                        _unitOfWork.BdcDocuments.Update(existingTinDoc);
                    }
                    else
                    {
                        var tinDocument = new BdcDocument
                        {
                            BdcCompanyId = company.Id,
                            DocumentType = DocumentType.TinCertificate,
                            DocumentNumber = dto.Tin.Trim(),
                            DocumentName = dto.TinDocumentFileName ?? "TIN Certificate",
                            FileUrl = dto.TinDocumentUrl.Trim(),
                            Status = DocumentVerificationStatus.Pending,
                            UploadedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.BdcDocuments.AddAsync(tinDocument);
                    }
                }

                // 4. Update registration status
                company.IsRegistrationCompleted = true;
                company.RegistrationCompletedAt = DateTime.UtcNow;
                company.RegistrationStatus = CompanyRegistrationStatus.DocumentationSubmitted;
                company.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.BdcCompanies.Update(company);
                await _unitOfWork.CommitAsync();

                _logger.Information("Full registration completed for BDC Company {CompanyId} ({CompanyName})", company.Id, company.CompanyName);

                return await GetDashboardStatusAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error completing full registration for user ID: {UserId}", userId);
                return ResponseDto<BdcDashboardStatusDto>.Fail("An error occurred while completing registration.", 500);
            }
        }

        public async Task<ResponseDto<BdcDocumentDto>> UploadDocumentAsync(string userId, UploadBdcDocumentDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.Warning("UploadDocumentAsync: Missing payload for user ID: {UserId}", userId);
                    return ResponseDto<BdcDocumentDto>.Fail("Upload payload is required.", 400);
                }

                _logger.Information("Uploading document of type {DocumentType} for user ID: {UserId}", dto.DocumentType, userId);
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || string.IsNullOrEmpty(user.BdcCompanyId))
                {
                    _logger.Warning("Unauthorized upload attempt: User {UserId} is not authorized for a BDC company", userId);
                    return ResponseDto<BdcDocumentDto>.Fail("Authorized BDC company user required.", 403);
                }

                var document = new BdcDocument
                {
                    BdcCompanyId = user.BdcCompanyId,
                    DocumentType = dto.DocumentType,
                    DocumentNumber = dto.DocumentNumber?.Trim(),
                    DocumentName = dto.DocumentName.Trim(),
                    FileUrl = dto.FileUrl.Trim(),
                    FileExtension = dto.FileExtension?.Trim(),
                    FileSizeBytes = dto.FileSizeBytes,
                    Status = DocumentVerificationStatus.Pending,
                    UploadedAt = DateTime.UtcNow
                };

                await _unitOfWork.BdcDocuments.AddAsync(document);
                await _unitOfWork.CommitAsync();

                var docDto = new BdcDocumentDto
                {
                    Id = document.Id,
                    CompanyId = document.BdcCompanyId,
                    DocumentType = document.DocumentType,
                    DocumentNumber = document.DocumentNumber,
                    DocumentName = document.DocumentName,
                    FileUrl = document.FileUrl,
                    Status = document.Status,
                    UploadedAt = document.UploadedAt
                };

                _logger.Information("Document {DocumentId} of type {DocumentType} uploaded successfully for company {CompanyId}",
                    document.Id, document.DocumentType, user.BdcCompanyId);
                return ResponseDto<BdcDocumentDto>.Success(docDto, "Document uploaded successfully.", 201);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error uploading document for user ID: {UserId}", userId);
                return ResponseDto<BdcDocumentDto>.Fail("An error occurred while uploading the document.", 500);
            }
        }

        public async Task<ResponseDto<List<BdcDocumentDto>>> GetCompanyDocumentsAsync(string userId)
        {
            try
            {
                _logger.Information("Fetching company documents for user ID: {UserId}", userId);
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || string.IsNullOrEmpty(user.BdcCompanyId))
                {
                    _logger.Warning("Unauthorized access: User {UserId} has no BDC company", userId);
                    return ResponseDto<List<BdcDocumentDto>>.Fail("Authorized BDC company user required.", 403);
                }

                var docs = await _unitOfWork.BdcDocuments.GetByCompanyIdAsync(user.BdcCompanyId);
                var dtos = docs.Select(d => new BdcDocumentDto
                {
                    Id = d.Id,
                    CompanyId = d.BdcCompanyId,
                    DocumentType = d.DocumentType,
                    DocumentNumber = d.DocumentNumber,
                    DocumentName = d.DocumentName,
                    FileUrl = d.FileUrl,
                    Status = d.Status,
                    RejectionReason = d.RejectionReason,
                    UploadedAt = d.UploadedAt
                }).ToList();

                _logger.Information("Retrieved {Count} documents for company {CompanyId}", dtos.Count, user.BdcCompanyId);
                return ResponseDto<List<BdcDocumentDto>>.Success(dtos, "Documents retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching documents for user ID: {UserId}", userId);
                return ResponseDto<List<BdcDocumentDto>>.Fail("An error occurred while fetching company documents.", 500);
            }
        }

        public async Task<ResponseDto<List<BdcCompanySummaryDto>>> GetAllBdcCompaniesAsync(int page = 1, int pageSize = 20, string? status = null)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 20;

                var companies = await _unitOfWork.BdcCompanies.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<CompanyRegistrationStatus>(status, true, out var parsedStatus))
                {
                    companies = companies.Where(c => c.RegistrationStatus == parsedStatus);
                }

                var paged = companies
                    .OrderByDescending(c => c.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new BdcCompanySummaryDto
                    {
                        Id = c.Id,
                        CompanyName = c.CompanyName,
                        OfficialEmail = c.OfficialEmail,
                        State = c.State,
                        City = c.City,
                        RegistrationStatus = c.RegistrationStatus.ToString(),
                        IsRegistrationCompleted = c.IsRegistrationCompleted,
                        IsActive = c.IsActive,
                        CreatedAt = c.CreatedAt
                    })
                    .ToList();

                return ResponseDto<List<BdcCompanySummaryDto>>.Success(paged, "BDC companies retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching BDC companies list");
                return ResponseDto<List<BdcCompanySummaryDto>>.Fail("An error occurred while fetching BDC companies.", 500);
            }
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> GetBdcCompanyByIdAsync(string companyId)
        {
            try
            {
                var company = await _unitOfWork.BdcCompanies.GetWithDetailsAsync(companyId);
                if (company == null)
                    return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company not found.", 404);

                if (company.OnboardingStatus != OnboardingStatus.Submitted &&
                    company.OnboardingStatus != OnboardingStatus.UnderReview)
                {
                    return ResponseDto<BdcDashboardStatusDto>.Fail(
                        $"Cannot review application in '{company.OnboardingStatus}' status.", 400);
                }

                var docs = await _unitOfWork.BdcDocuments.GetByCompanyIdAsync(company.Id);
                var docDtos = docs.Select(d => new BdcDocumentDto
                {
                    Id = d.Id,
                    CompanyId = d.BdcCompanyId,
                    DocumentType = d.DocumentType,
                    DocumentNumber = d.DocumentNumber,
                    DocumentName = d.DocumentName,
                    FileUrl = d.FileUrl,
                    Status = d.Status,
                    RejectionReason = d.RejectionReason,
                    UploadedAt = d.UploadedAt
                }).ToList();

                var statusDto = new BdcDashboardStatusDto
                {
                    CompanyId = company.Id,
                    CompanyName = company.CompanyName,
                    Email = company.OfficialEmail,
                    State = company.State,
                    City = company.City,
                    Town = company.Town,
                    Tin = company.Tin,
                    CacRegistrationNumber = company.CacRegistrationNumber,
                    RegistrationStatus = company.RegistrationStatus.ToString(),
                    IsRegistrationCompleted = company.IsRegistrationCompleted,
                    UploadedDocuments = docDtos
                };

                return ResponseDto<BdcDashboardStatusDto>.Success(statusDto, "BDC company retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching BDC company {CompanyId}", companyId);
                return ResponseDto<BdcDashboardStatusDto>.Fail("An error occurred while fetching BDC company.", 500);
            }
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> ReviewBdcApplicationAsync(string companyId, string adminUserId, BdcReviewDecisionDto dto)
        {
            try
            {
                var company = await _unitOfWork.BdcCompanies.GetByIdAsync(companyId);
                if (company == null)
                    return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company not found.", 404);

                if (company.OnboardingStatus != OnboardingStatus.Submitted &&
                    company.OnboardingStatus != OnboardingStatus.UnderReview)
                {
                    return ResponseDto<BdcDashboardStatusDto>.Fail(
                        $"Cannot review application in '{company.OnboardingStatus}' status.", 400);
                }

                if (!dto.Approved && string.IsNullOrWhiteSpace(dto.Reason))
                    return ResponseDto<BdcDashboardStatusDto>.Fail("A rejection reason is required when rejecting an application.", 400);

                company.RegistrationStatus = dto.Approved
                    ? CompanyRegistrationStatus.Verified
                    : CompanyRegistrationStatus.Rejected;
                company.OnboardingStatus = dto.Approved
                    ? OnboardingStatus.Approved
                    : OnboardingStatus.Rejected;
                company.ApprovalStatus = dto.Approved
                    ? ApprovalStatus.Approved
                    : ApprovalStatus.Rejected;
                company.Version++;
                company.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.BdcCompanies.Update(company);
                await _unitOfWork.BdcOnboardingHistories.AddAsync(new BdcOnboardingHistory
                {
                    BdcCompanyId = company.Id,
                    ActorUserId = adminUserId,
                    FromStatus = company.OnboardingStatus,
                    ToStatus = dto.Approved ? OnboardingStatus.Approved : OnboardingStatus.Rejected,
                    Action = dto.Approved ? "ApplicationApproved" : "ApplicationRejected",
                    Comment = dto.Reason
                });
                await _unitOfWork.CommitAsync();

                await _auditService.LogAsync(
                    action: dto.Approved ? "BdcApplicationApproved" : "BdcApplicationRejected",
                    description: $"Admin {adminUserId} {(dto.Approved ? "approved" : "rejected")} BDC company {company.CompanyName}.",
                    userId: adminUserId,
                    bdcCompanyId: company.Id,
                    entityName: nameof(BdcCompany),
                    entityId: company.Id,
                    outcome: "Success",
                    metadata: dto.Reason);

                return await GetBdcCompanyByIdAsync(companyId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error reviewing BDC application {CompanyId}", companyId);
                return ResponseDto<BdcDashboardStatusDto>.Fail("An error occurred while reviewing BDC application.", 500);
            }
        }

        public async Task<ResponseDto<BdcDocumentDto>> ReviewBdcDocumentAsync(string companyId, string documentId, string adminUserId, DocumentReviewDecisionDto dto)
        {
            try
            {
                var document = await _unitOfWork.BdcDocuments.GetByIdAsync(documentId);
                if (document == null || document.BdcCompanyId != companyId)
                    return ResponseDto<BdcDocumentDto>.Fail("BDC document not found.", 404);

                if (!dto.Approved && string.IsNullOrWhiteSpace(dto.RejectionReason))
                    return ResponseDto<BdcDocumentDto>.Fail("A rejection reason is required when rejecting a document.", 400);

                document.Status = dto.Approved
                    ? DocumentVerificationStatus.Approved
                    : DocumentVerificationStatus.Rejected;
                document.RejectionReason = dto.Approved ? null : dto.RejectionReason;
                document.VerifiedAt = DateTime.UtcNow;
                document.VerifiedByUserId = adminUserId;

                _unitOfWork.BdcDocuments.Update(document);
                await _unitOfWork.CommitAsync();

                await _auditService.LogAsync(
                    action: dto.Approved ? "BdcDocumentVerified" : "BdcDocumentRejected",
                    description: $"Admin {adminUserId} {(dto.Approved ? "verified" : "rejected")} document {document.DocumentName}.",
                    userId: adminUserId,
                    bdcCompanyId: companyId,
                    entityName: nameof(BdcDocument),
                    entityId: document.Id,
                    outcome: "Success",
                    metadata: dto.RejectionReason);

                return ResponseDto<BdcDocumentDto>.Success(new BdcDocumentDto
                {
                    Id = document.Id,
                    CompanyId = document.BdcCompanyId,
                    DocumentType = document.DocumentType,
                    DocumentNumber = document.DocumentNumber,
                    DocumentName = document.DocumentName,
                    FileUrl = document.FileUrl,
                    Status = document.Status,
                    RejectionReason = document.RejectionReason,
                    UploadedAt = document.UploadedAt
                }, "Document review recorded successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error reviewing BDC document {DocumentId}", documentId);
                return ResponseDto<BdcDocumentDto>.Fail("An error occurred while reviewing BDC document.", 500);
            }
        }

        private async Task<(BdcCompany? company, ResponseDto<T>? error)> GetTenantCompanyAsync<T>(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (null, ResponseDto<T>.Fail("User not found.", 404));

            if (string.IsNullOrEmpty(user.BdcCompanyId))
                return (null, ResponseDto<T>.Fail("User is not associated with a BDC company.", 400));

            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(user.BdcCompanyId);
            if (company == null)
                return (null, ResponseDto<T>.Fail("BDC company record not found.", 404));

            return (company, null);
        }

        private async Task RecordHistoryAsync(string companyId, string? actorUserId, OnboardingStatus from, OnboardingStatus to, string action, string? comment = null)
        {
            await _unitOfWork.BdcOnboardingHistories.AddAsync(new BdcOnboardingHistory
            {
                BdcCompanyId = companyId,
                ActorUserId = actorUserId,
                FromStatus = from,
                ToStatus = to,
                Action = action,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            });
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> UpdateDraftAsync(string userId, UpdateBdcDraftDto dto)
        {
            var (company, error) = await GetTenantCompanyAsync<BdcDashboardStatusDto>(userId);
            if (error != null) return error;

            if (company!.OperationalStatus == OperationalStatus.Suspended)
                return ResponseDto<BdcDashboardStatusDto>.Fail("Suspended BDCs cannot perform this operation.", 403);

            if (company.OnboardingStatus != OnboardingStatus.Draft &&
                company.OnboardingStatus != OnboardingStatus.AdditionalInformationRequired)
            {
                return ResponseDto<BdcDashboardStatusDto>.Fail(
                    $"Application cannot be edited in '{company.OnboardingStatus}' status.", 400);
            }

            if (!string.IsNullOrWhiteSpace(dto.CompanyName)) company.CompanyName = dto.CompanyName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) company.PhoneNumber = dto.PhoneNumber.Trim();
            if (!string.IsNullOrWhiteSpace(dto.State)) company.State = dto.State.Trim();
            if (!string.IsNullOrWhiteSpace(dto.City)) company.City = dto.City.Trim();
            if (dto.Town != null) company.Town = dto.Town.Trim();
            if (dto.Address != null) company.Address = dto.Address.Trim();
            if (dto.Tin != null) company.Tin = dto.Tin.Trim();
            if (dto.CacRegistrationNumber != null) company.CacRegistrationNumber = dto.CacRegistrationNumber.Trim();
            if (dto.CbnLicenseNumber != null) company.CbnLicenseNumber = dto.CbnLicenseNumber.Trim();

            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, userId, company.OnboardingStatus, company.OnboardingStatus, "DraftUpdated");
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcDraftUpdated", "BDC draft profile updated.", userId, company.Id, nameof(BdcCompany), company.Id);
            return await GetDashboardStatusAsync(userId);
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> SubmitApplicationAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<BdcDashboardStatusDto>(userId);
            if (error != null) return error;

            if (company!.OnboardingStatus != OnboardingStatus.Draft &&
                company.OnboardingStatus != OnboardingStatus.AdditionalInformationRequired)
            {
                return ResponseDto<BdcDashboardStatusDto>.Fail(
                    $"Cannot submit application from '{company.OnboardingStatus}' status.", 400);
            }

            var fromStatus = company.OnboardingStatus;
            company.OnboardingStatus = OnboardingStatus.Submitted;
            company.RegistrationStatus = CompanyRegistrationStatus.DocumentationSubmitted;
            company.IsRegistrationCompleted = true;
            company.RegistrationCompletedAt ??= DateTime.UtcNow;
            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, userId, fromStatus, OnboardingStatus.Submitted, "ApplicationSubmitted");
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcApplicationSubmitted", "BDC onboarding application submitted.", userId, company.Id, nameof(BdcCompany), company.Id);
            return await GetDashboardStatusAsync(userId);
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> RespondToAdditionalInfoAsync(string userId, RespondAdditionalInfoDto dto)
        {
            var (company, error) = await GetTenantCompanyAsync<BdcDashboardStatusDto>(userId);
            if (error != null) return error;

            if (company!.OnboardingStatus != OnboardingStatus.AdditionalInformationRequired)
                return ResponseDto<BdcDashboardStatusDto>.Fail("Application is not awaiting additional information.", 400);

            company.OnboardingStatus = OnboardingStatus.Submitted;
            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, userId, OnboardingStatus.AdditionalInformationRequired, OnboardingStatus.Submitted, "AdditionalInfoResponded", dto.ResponseMessage);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcAdditionalInfoResponded", "BDC responded to additional information request.", userId, company.Id, nameof(BdcCompany), company.Id);
            return await GetDashboardStatusAsync(userId);
        }

        public async Task<ResponseDto<List<BdcOnboardingHistoryDto>>> GetOwnHistoryAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<List<BdcOnboardingHistoryDto>>(userId);
            if (error != null) return error;
            return await GetCompanyHistoryAsync(company!.Id);
        }

        public async Task<ResponseDto<BdcBranchDto>> AddBranchAsync(string userId, CreateBdcBranchDto dto)
        {
            var (company, error) = await GetTenantCompanyAsync<BdcBranchDto>(userId);
            if (error != null) return error;

            if (company!.OperationalStatus == OperationalStatus.Suspended)
                return ResponseDto<BdcBranchDto>.Fail("Suspended BDCs cannot add branches.", 403);

            var branch = new BdcBranch
            {
                BdcCompanyId = company.Id,
                BranchName = dto.BranchName.Trim(),
                Address = dto.Address.Trim(),
                State = dto.State.Trim(),
                City = dto.City.Trim(),
                PhoneNumber = dto.PhoneNumber?.Trim(),
                Email = dto.Email?.Trim(),
                IsHeadOffice = dto.IsHeadOffice
            };

            await _unitOfWork.BdcBranches.AddAsync(branch);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcBranchAdded", $"Branch '{branch.BranchName}' added.", userId, company.Id, nameof(BdcBranch), branch.Id);

            return ResponseDto<BdcBranchDto>.Success(new BdcBranchDto
            {
                Id = branch.Id,
                BdcCompanyId = branch.BdcCompanyId,
                BranchName = branch.BranchName,
                Address = branch.Address,
                State = branch.State,
                City = branch.City,
                PhoneNumber = branch.PhoneNumber,
                Email = branch.Email,
                IsHeadOffice = branch.IsHeadOffice,
                IsActive = branch.IsActive,
                CreatedAt = branch.CreatedAt
            }, "Branch added successfully.", 201);
        }

        public async Task<ResponseDto<List<BdcBranchDto>>> GetOwnBranchesAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<List<BdcBranchDto>>(userId);
            if (error != null) return error;
            return await GetCompanyBranchesAsync(company!.Id);
        }

        public async Task<ResponseDto<BdcDirectorDto>> AddDirectorAsync(string userId, CreateBdcDirectorDto dto)
        {
            var (company, error) = await GetTenantCompanyAsync<BdcDirectorDto>(userId);
            if (error != null) return error;

            if (company!.OperationalStatus == OperationalStatus.Suspended)
                return ResponseDto<BdcDirectorDto>.Fail("Suspended BDCs cannot add directors.", 403);

            var director = new BdcDirector
            {
                BdcCompanyId = company.Id,
                FullName = dto.FullName.Trim(),
                Email = dto.Email?.Trim(),
                PhoneNumber = dto.PhoneNumber?.Trim(),
                Role = dto.Role.Trim(),
                BvnLast4 = !string.IsNullOrEmpty(dto.Bvn) && dto.Bvn.Length >= 4 ? dto.Bvn[^4..] : null,
                BvnProtected = !string.IsNullOrEmpty(dto.Bvn) ? Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(dto.Bvn))) : null,
                NinLast4 = !string.IsNullOrEmpty(dto.Nin) && dto.Nin.Length >= 4 ? dto.Nin[^4..] : null,
                NinProtected = !string.IsNullOrEmpty(dto.Nin) ? Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(dto.Nin))) : null
            };

            await _unitOfWork.BdcDirectors.AddAsync(director);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcDirectorAdded", $"Director '{director.FullName}' added.", userId, company.Id, nameof(BdcDirector), director.Id);

            return ResponseDto<BdcDirectorDto>.Success(new BdcDirectorDto
            {
                Id = director.Id,
                BdcCompanyId = director.BdcCompanyId,
                FullName = director.FullName,
                Email = director.Email,
                PhoneNumber = director.PhoneNumber,
                Role = director.Role,
                MaskedBvn = director.BvnLast4 != null ? $"*******{director.BvnLast4}" : null,
                MaskedNin = director.NinLast4 != null ? $"*******{director.NinLast4}" : null,
                VerificationStatus = director.VerificationStatus,
                CreatedAt = director.CreatedAt
            }, "Director added successfully.", 201);
        }

        public async Task<ResponseDto<List<BdcDirectorDto>>> GetOwnDirectorsAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<List<BdcDirectorDto>>(userId);
            if (error != null) return error;
            return await GetCompanyDirectorsAsync(company!.Id);
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> StartReviewAsync(string companyId, string adminUserId)
        {
            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(companyId);
            if (company == null) return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company not found.", 404);

            if (company.OnboardingStatus != OnboardingStatus.Submitted)
                return ResponseDto<BdcDashboardStatusDto>.Fail($"Cannot start review from '{company.OnboardingStatus}' status.", 400);

            company.OnboardingStatus = OnboardingStatus.UnderReview;
            company.RegistrationStatus = CompanyRegistrationStatus.UnderReview;
            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, adminUserId, OnboardingStatus.Submitted, OnboardingStatus.UnderReview, "ReviewStarted");
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcReviewStarted", $"Admin {adminUserId} started review.", adminUserId, company.Id, nameof(BdcCompany), company.Id);
            return await GetBdcCompanyByIdAsync(companyId);
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> RequestAdditionalInfoAsync(string companyId, string adminUserId, RequestAdditionalInfoDto dto)
        {
            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(companyId);
            if (company == null) return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company not found.", 404);

            if (company.OnboardingStatus != OnboardingStatus.Submitted && company.OnboardingStatus != OnboardingStatus.UnderReview)
                return ResponseDto<BdcDashboardStatusDto>.Fail($"Cannot request additional info from '{company.OnboardingStatus}' status.", 400);

            var fromStatus = company.OnboardingStatus;
            company.OnboardingStatus = OnboardingStatus.AdditionalInformationRequired;
            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, adminUserId, fromStatus, OnboardingStatus.AdditionalInformationRequired, "AdditionalInfoRequested", dto.Message);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcAdditionalInfoRequested", $"Admin {adminUserId} requested additional info.", adminUserId, company.Id, nameof(BdcCompany), company.Id, "Success", dto.Message);
            return await GetBdcCompanyByIdAsync(companyId);
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> ActivateBdcAsync(string companyId, string adminUserId)
        {
            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(companyId);
            if (company == null) return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company not found.", 404);

            if (company.ApprovalStatus != ApprovalStatus.Approved)
                return ResponseDto<BdcDashboardStatusDto>.Fail("Only approved BDCs can be activated.", 400);

            if (company.OperationalStatus == OperationalStatus.Active)
                return ResponseDto<BdcDashboardStatusDto>.Fail("BDC is already active.", 400);

            company.OperationalStatus = OperationalStatus.Active;
            company.IsActive = true;
            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, adminUserId, company.OnboardingStatus, company.OnboardingStatus, "BdcActivated");
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcActivated", $"Admin {adminUserId} activated BDC.", adminUserId, company.Id, nameof(BdcCompany), company.Id);
            return await GetBdcCompanyByIdAsync(companyId);
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> SuspendBdcAsync(string companyId, string adminUserId, OperationalStatusActionDto dto)
        {
            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(companyId);
            if (company == null) return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company not found.", 404);

            if (company.OperationalStatus != OperationalStatus.Active)
                return ResponseDto<BdcDashboardStatusDto>.Fail("Only active BDCs can be suspended.", 400);

            company.OperationalStatus = OperationalStatus.Suspended;
            company.IsActive = false;
            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, adminUserId, company.OnboardingStatus, company.OnboardingStatus, "BdcSuspended", dto.Reason);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcSuspended", $"Admin {adminUserId} suspended BDC.", adminUserId, company.Id, nameof(BdcCompany), company.Id, "Success", dto.Reason);
            return await GetBdcCompanyByIdAsync(companyId);
        }

        public async Task<ResponseDto<BdcDashboardStatusDto>> ReactivateBdcAsync(string companyId, string adminUserId, OperationalStatusActionDto dto)
        {
            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(companyId);
            if (company == null) return ResponseDto<BdcDashboardStatusDto>.Fail("BDC company not found.", 404);

            if (company.OperationalStatus != OperationalStatus.Suspended || company.ApprovalStatus != ApprovalStatus.Approved)
                return ResponseDto<BdcDashboardStatusDto>.Fail("Only suspended approved BDCs can be reactivated.", 400);

            company.OperationalStatus = OperationalStatus.Active;
            company.IsActive = true;
            company.Version++;
            company.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BdcCompanies.Update(company);
            await RecordHistoryAsync(company.Id, adminUserId, company.OnboardingStatus, company.OnboardingStatus, "BdcReactivated", dto.Reason);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcReactivated", $"Admin {adminUserId} reactivated BDC.", adminUserId, company.Id, nameof(BdcCompany), company.Id, "Success", dto.Reason);
            return await GetBdcCompanyByIdAsync(companyId);
        }

        public async Task<ResponseDto<List<BdcOnboardingHistoryDto>>> GetCompanyHistoryAsync(string companyId)
        {
            var histories = (await _unitOfWork.BdcOnboardingHistories.GetAllAsync())
                .Where(h => h.BdcCompanyId == companyId);
            var dtos = histories
                .OrderByDescending(h => h.CreatedAt)
                .Select(h => new BdcOnboardingHistoryDto
                {
                    Id = h.Id,
                    BdcCompanyId = h.BdcCompanyId,
                    ActorUserId = h.ActorUserId,
                    FromStatus = h.FromStatus.ToString(),
                    ToStatus = h.ToStatus.ToString(),
                    Action = h.Action,
                    Comment = h.Comment,
                    CreatedAt = h.CreatedAt
                }).ToList();

            return ResponseDto<List<BdcOnboardingHistoryDto>>.Success(dtos, "Onboarding history retrieved successfully.");
        }

        public async Task<ResponseDto<List<BdcBranchDto>>> GetCompanyBranchesAsync(string companyId)
        {
            var branches = (await _unitOfWork.BdcBranches.GetAllAsync())
                .Where(b => b.BdcCompanyId == companyId);
            var dtos = branches.Select(b => new BdcBranchDto
            {
                Id = b.Id,
                BdcCompanyId = b.BdcCompanyId,
                BranchName = b.BranchName,
                Address = b.Address,
                State = b.State,
                City = b.City,
                PhoneNumber = b.PhoneNumber,
                Email = b.Email,
                IsHeadOffice = b.IsHeadOffice,
                IsActive = b.IsActive,
                CreatedAt = b.CreatedAt
            }).ToList();

            return ResponseDto<List<BdcBranchDto>>.Success(dtos, "Branches retrieved successfully.");
        }

        public async Task<ResponseDto<List<BdcDirectorDto>>> GetCompanyDirectorsAsync(string companyId)
        {
            var directors = (await _unitOfWork.BdcDirectors.GetAllAsync())
                .Where(d => d.BdcCompanyId == companyId);
            var dtos = directors.Select(d => new BdcDirectorDto
            {
                Id = d.Id,
                BdcCompanyId = d.BdcCompanyId,
                FullName = d.FullName,
                Email = d.Email,
                PhoneNumber = d.PhoneNumber,
                Role = d.Role,
                MaskedBvn = d.BvnLast4 != null ? $"*******{d.BvnLast4}" : null,
                MaskedNin = d.NinLast4 != null ? $"*******{d.NinLast4}" : null,
                VerificationStatus = d.VerificationStatus,
                CreatedAt = d.CreatedAt
            }).ToList();

            return ResponseDto<List<BdcDirectorDto>>.Success(dtos, "Directors retrieved successfully.");
        }
    }
}
