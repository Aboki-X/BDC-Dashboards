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
        private readonly ILogger _logger;

        public BdcCompanyService(
            IUnitOfWork unitOfWork,
            UserManager<AbokiFxUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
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
    }
}
