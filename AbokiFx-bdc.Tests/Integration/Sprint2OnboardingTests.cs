using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Constants;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;

namespace AbokiFx_bdc.Tests.Integration
{
    public class Sprint2OnboardingTests : IClassFixture<Sprint1ApiFactory>
    {
        private readonly Sprint1ApiFactory _factory;

        public Sprint2OnboardingTests(Sprint1ApiFactory factory)
        {
            _factory = factory;
        }

        private string GenerateTestJwt(string userId, string email, string role, string? companyId = null)
        {
            using var scope = _factory.Services.CreateScope();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            if (!string.IsNullOrEmpty(companyId))
                claims.Add(new Claim("CompanyId", companyId));

            var secret = config["jwtSettings:Secret"] ?? "DefaultSuperSecretKeyForDevelopmentPurposesOnly123456";
            var issuer = config["jwtSettings:ValidIssuer"] ?? "AbokiFx";
            var audience = config["jwtSettings:ValidAudience"] ?? "AbokiFx-bdc";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<(BdcCompany company, AbokiFxUser bdcUser, AbokiFxUser adminUser)> SeedAsync()
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AbokiFxContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AbokiFxUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var role in new[] { RoleConstants.Admin, RoleConstants.BdcAdmin })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var company = new BdcCompany
            {
                Id = $"comp-s2-{Guid.NewGuid()}",
                CompanyName = "Sprint2 BDC Ltd",
                OfficialEmail = $"s2-{Guid.NewGuid()}@bdc.com",
                State = "Lagos",
                City = "VI",
                OnboardingStatus = OnboardingStatus.Draft,
                ApprovalStatus = ApprovalStatus.Pending,
                OperationalStatus = OperationalStatus.Inactive
            };
            context.BdcCompanies.Add(company);
            await context.SaveChangesAsync();

            var bdcUser = new AbokiFxUser
            {
                UserName = $"bdc-{Guid.NewGuid()}@bdc.com",
                Email = $"bdc-{Guid.NewGuid()}@bdc.com",
                FirstName = "Test",
                LastName = "Bdc",
                EmailConfirmed = true,
                BdcCompanyId = company.Id
            };
            await userManager.CreateAsync(bdcUser, "Test@1234");
            await userManager.AddToRoleAsync(bdcUser, RoleConstants.BdcAdmin);

            var adminUser = new AbokiFxUser
            {
                UserName = $"adm-{Guid.NewGuid()}@abokifx-bdc.com",
                Email = $"adm-{Guid.NewGuid()}@abokifx-bdc.com",
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin@1234");
            await userManager.AddToRoleAsync(adminUser, RoleConstants.Admin);

            return (company, bdcUser, adminUser);
        }

        [Fact]
        public async Task Full_Onboarding_Lifecycle_Branches_Directors_Activation_And_Suspension_Work()
        {
            var (company, bdcUser, adminUser) = await SeedAsync();
            var bdcClient = _factory.CreateClient();
            bdcClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(bdcUser.Id, bdcUser.Email!, RoleConstants.BdcAdmin, company.Id));

            var adminClient = _factory.CreateClient();
            adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(adminUser.Id, adminUser.Email!, RoleConstants.Admin));

            // 1. Update draft
            var draftRes = await bdcClient.PutAsJsonAsync("/api/BdcCompany/draft", new UpdateBdcDraftDto
            {
                CbnLicenseNumber = "CBN/BDC/2026/001",
                Tin = "12345678-0001"
            });
            Assert.Equal(HttpStatusCode.OK, draftRes.StatusCode);

            // 2. Add branch
            var branchRes = await bdcClient.PostAsJsonAsync("/api/BdcCompany/branches", new CreateBdcBranchDto
            {
                BranchName = "Victoria Island HQ",
                Address = "10 Adeola Odeku",
                State = "Lagos",
                City = "VI",
                IsHeadOffice = true
            });
            Assert.Equal(HttpStatusCode.Created, branchRes.StatusCode);

            // 3. Add director & verify BVN/NIN are masked
            var dirRes = await bdcClient.PostAsJsonAsync("/api/BdcCompany/directors", new CreateBdcDirectorDto
            {
                FullName = "Jane Doe",
                Bvn = "12345678901",
                Nin = "98765432109"
            });
            Assert.Equal(HttpStatusCode.Created, dirRes.StatusCode);
            var dirBody = await dirRes.Content.ReadFromJsonAsync<ResponseDto<BdcDirectorDto>>();
            Assert.Equal("*******8901", dirBody!.Data!.MaskedBvn);
            Assert.Equal("*******2109", dirBody.Data.MaskedNin);

            // 4. Submit application
            var submitRes = await bdcClient.PostAsync("/api/BdcCompany/submit", null);
            Assert.Equal(HttpStatusCode.OK, submitRes.StatusCode);

            // 5. Admin starts review & requests additional info
            var startRes = await adminClient.PostAsync($"/api/bdc-admin/companies/{company.Id}/start-review", null);
            Assert.Equal(HttpStatusCode.OK, startRes.StatusCode);

            var reqInfoRes = await adminClient.PostAsJsonAsync($"/api/bdc-admin/companies/{company.Id}/request-additional-info",
                new RequestAdditionalInfoDto { Message = "Please clarify CBN licence issue date." });
            Assert.Equal(HttpStatusCode.OK, reqInfoRes.StatusCode);

            // 6. BDC responds and resubmits
            var respRes = await bdcClient.PostAsJsonAsync("/api/BdcCompany/respond-additional-info",
                new RespondAdditionalInfoDto { ResponseMessage = "Issued Jan 2026." });
            Assert.Equal(HttpStatusCode.OK, respRes.StatusCode);

            // 7. Admin approves, activates, suspends, and reactivates
            var approveRes = await adminClient.PostAsJsonAsync($"/api/bdc-admin/companies/{company.Id}/review",
                new BdcReviewDecisionDto { Approved = true, Reason = "Verified" });
            Assert.Equal(HttpStatusCode.OK, approveRes.StatusCode);

            // Double approval must be rejected
            var doubleApproveRes = await adminClient.PostAsJsonAsync($"/api/bdc-admin/companies/{company.Id}/review",
                new BdcReviewDecisionDto { Approved = true, Reason = "Duplicate" });
            Assert.Equal(HttpStatusCode.BadRequest, doubleApproveRes.StatusCode);

            var activateRes = await adminClient.PostAsync($"/api/bdc-admin/companies/{company.Id}/activate", null);
            Assert.Equal(HttpStatusCode.OK, activateRes.StatusCode);

            var suspendRes = await adminClient.PostAsJsonAsync($"/api/bdc-admin/companies/{company.Id}/suspend",
                new OperationalStatusActionDto { Reason = "Compliance audit" });
            Assert.Equal(HttpStatusCode.OK, suspendRes.StatusCode);

            // Suspended BDC cannot add branches
            var suspendedBranchRes = await bdcClient.PostAsJsonAsync("/api/BdcCompany/branches", new CreateBdcBranchDto
            {
                BranchName = "Blocked Branch",
                Address = "1 Test St",
                State = "Lagos",
                City = "Ikeja"
            });
            Assert.Equal(HttpStatusCode.Forbidden, suspendedBranchRes.StatusCode);

            var reactivateRes = await adminClient.PostAsJsonAsync($"/api/bdc-admin/companies/{company.Id}/reactivate",
                new OperationalStatusActionDto { Reason = "Audit cleared" });
            Assert.Equal(HttpStatusCode.OK, reactivateRes.StatusCode);

            // 8. History is recorded
            var historyRes = await bdcClient.GetAsync("/api/BdcCompany/history");
            Assert.Equal(HttpStatusCode.OK, historyRes.StatusCode);
            var historyBody = await historyRes.Content.ReadFromJsonAsync<ResponseDto<List<BdcOnboardingHistoryDto>>>();
            Assert.True(historyBody!.Data!.Count >= 6);
        }
    }
}
