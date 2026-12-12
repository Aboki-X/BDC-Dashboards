using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Constants;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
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
    public class Sprint1ApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = $"AbokiFxTestDb_{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AbokiFxContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<AbokiFxContext>(options =>
                {
                    options.UseInMemoryDatabase(_dbName);
                });
            });
        }
    }

    public class Sprint1FoundationTests : IClassFixture<Sprint1ApiFactory>
    {
        private readonly Sprint1ApiFactory _factory;

        public Sprint1FoundationTests(Sprint1ApiFactory factory)
        {
            _factory = factory;
        }

        private string GenerateTestJwt(string userId, string email, string role, string? companyId = null, DateTime? expires = null)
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
            {
                claims.Add(new Claim("CompanyId", companyId));
            }

            var secret = config["jwtSettings:Secret"] ?? "DefaultSuperSecretKeyForDevelopmentPurposesOnly123456";
            var issuer = config["jwtSettings:ValidIssuer"] ?? "AbokiFx";
            var audience = config["jwtSettings:ValidAudience"] ?? "AbokiFx-bdc";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires ?? DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<(BdcCompany companyA, AbokiFxUser userA, BdcCompany companyB, AbokiFxUser userB, AbokiFxUser adminUser)> SeedTestTenantsAsync()
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AbokiFxContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AbokiFxUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var role in new[] { RoleConstants.Admin, RoleConstants.BdcAdmin, RoleConstants.BdcStaff })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var companyA = new BdcCompany
            {
                Id = $"comp-a-{Guid.NewGuid()}",
                CompanyName = "Alpha BDC Ltd",
                OfficialEmail = $"alpha-{Guid.NewGuid()}@bdc.com",
                State = "Lagos",
                City = "Ikeja",
                OnboardingStatus = OnboardingStatus.Submitted
            };
            var companyB = new BdcCompany
            {
                Id = $"comp-b-{Guid.NewGuid()}",
                CompanyName = "Beta BDC Ltd",
                OfficialEmail = $"beta-{Guid.NewGuid()}@bdc.com",
                State = "Abuja",
                City = "Wuse"
            };

            context.BdcCompanies.AddRange(companyA, companyB);
            context.BdcDocuments.Add(new BdcDocument
            {
                Id = $"doc-b-{Guid.NewGuid()}",
                BdcCompanyId = companyB.Id,
                DocumentType = DocumentType.CacCertificate,
                DocumentName = "Beta Secret CAC.pdf",
                FileUrl = "https://example.com/beta-cac.pdf"
            });
            await context.SaveChangesAsync();

            var userA = new AbokiFxUser
            {
                UserName = $"usera-{Guid.NewGuid()}@bdc.com",
                Email = $"usera-{Guid.NewGuid()}@bdc.com",
                FirstName = "Alice",
                LastName = "Alpha",
                EmailConfirmed = true,
                BdcCompanyId = companyA.Id
            };
            await userManager.CreateAsync(userA, "Test@1234");
            await userManager.AddToRoleAsync(userA, RoleConstants.BdcAdmin);

            var userB = new AbokiFxUser
            {
                UserName = $"userb-{Guid.NewGuid()}@bdc.com",
                Email = $"userb-{Guid.NewGuid()}@bdc.com",
                FirstName = "Bob",
                LastName = "Beta",
                EmailConfirmed = true,
                BdcCompanyId = companyB.Id
            };
            await userManager.CreateAsync(userB, "Test@1234");
            await userManager.AddToRoleAsync(userB, RoleConstants.BdcAdmin);

            var adminEmail = $"admin-{Guid.NewGuid()}@abokifx-bdc.com";
            var adminUser = new AbokiFxUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Platform",
                LastName = "Admin",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin@1234");
            await userManager.AddToRoleAsync(adminUser, RoleConstants.Admin);

            return (companyA, userA, companyB, userB, adminUser);
        }

        [Fact]
        public async Task Unauthenticated_Requests_To_Protected_Endpoints_Return_401()
        {
            var client = _factory.CreateClient();

            var dashboardRes = await client.GetAsync("/api/BdcCompany/dashboard");
            var adminRes = await client.GetAsync("/api/bdc-admin/companies");

            Assert.Equal(HttpStatusCode.Unauthorized, dashboardRes.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, adminRes.StatusCode);
        }

        [Fact]
        public async Task Invalid_Or_Expired_Token_Is_Rejected_With_401()
        {
            var client = _factory.CreateClient();
            var expiredToken = GenerateTestJwt("u1", "u1@test.com", RoleConstants.BdcAdmin, "c1", DateTime.UtcNow.AddMinutes(-10));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", expiredToken);

            var res = await client.GetAsync("/api/BdcCompany/dashboard");
            Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.jwt.token");
            var resInvalid = await client.GetAsync("/api/BdcCompany/dashboard");
            Assert.Equal(HttpStatusCode.Unauthorized, resInvalid.StatusCode);
        }

        [Fact]
        public async Task Authenticated_BdcUser_Can_Access_Own_Dashboard_And_Cannot_Access_Admin()
        {
            var (companyA, userA, _, _, _) = await SeedTestTenantsAsync();
            var client = _factory.CreateClient();
            var tokenA = GenerateTestJwt(userA.Id, userA.Email!, RoleConstants.BdcAdmin, companyA.Id);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenA);

            var dashboardRes = await client.GetAsync("/api/BdcCompany/dashboard");
            Assert.Equal(HttpStatusCode.OK, dashboardRes.StatusCode);

            var adminRes = await client.GetAsync("/api/bdc-admin/companies");
            Assert.Equal(HttpStatusCode.Forbidden, adminRes.StatusCode);
        }

        [Fact]
        public async Task Tenant_Isolation_Prevents_BdcA_From_Accessing_BdcB_Records_Even_With_Client_Supplied_Id()
        {
            var (companyA, userA, companyB, _, _) = await SeedTestTenantsAsync();
            var client = _factory.CreateClient();
            var tokenA = GenerateTestJwt(userA.Id, userA.Email!, RoleConstants.BdcAdmin, companyA.Id);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenA);

            // Attempt to pass BDC B's ID via query string or header
            var req = new HttpRequestMessage(HttpMethod.Get, $"/api/BdcCompany/dashboard?companyId={companyB.Id}&bdcCompanyId={companyB.Id}");
            req.Headers.Add("X-Company-Id", companyB.Id);
            var dashboardRes = await client.SendAsync(req);

            Assert.Equal(HttpStatusCode.OK, dashboardRes.StatusCode);
            var body = await dashboardRes.Content.ReadFromJsonAsync<ResponseDto<BdcDashboardStatusDto>>();
            Assert.NotNull(body?.Data);
            Assert.Equal(companyA.Id, body!.Data!.CompanyId);
            Assert.NotEqual(companyB.Id, body.Data.CompanyId);

            // BDC A's documents endpoint must not return BDC B's documents
            var docsRes = await client.GetAsync("/api/BdcCompany/documents");
            Assert.Equal(HttpStatusCode.OK, docsRes.StatusCode);
            var docsBody = await docsRes.Content.ReadFromJsonAsync<ResponseDto<List<BdcDocumentDto>>>();
            Assert.NotNull(docsBody?.Data);
            Assert.DoesNotContain(docsBody!.Data!, d => d.CompanyId == companyB.Id);
        }

        [Fact]
        public async Task PlatformAdmin_Can_List_And_Review_Bdc_And_Generate_Audit_Log()
        {
            var (companyA, _, _, _, adminUser) = await SeedTestTenantsAsync();
            var client = _factory.CreateClient();
            var adminToken = GenerateTestJwt(adminUser.Id, adminUser.Email!, RoleConstants.Admin);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

            var listRes = await client.GetAsync("/api/bdc-admin/companies");
            Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);

            var reviewRes = await client.PostAsJsonAsync($"/api/bdc-admin/companies/{companyA.Id}/review", new BdcReviewDecisionDto
            {
                Approved = true,
                Reason = "All compliance checks passed"
            });
            Assert.Equal(HttpStatusCode.OK, reviewRes.StatusCode);

            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AbokiFxContext>();
            var auditLogs = await context.UserActivityLogs
                .Where(l => l.BdcCompanyId == companyA.Id && l.Action == "BdcApplicationApproved")
                .ToListAsync();

            Assert.NotEmpty(auditLogs);
            Assert.Equal(adminUser.Id, auditLogs[0].UserId);
            Assert.Equal("Success", auditLogs[0].Outcome);
        }
    }
}
