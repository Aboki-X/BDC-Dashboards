using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Constants;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Identity;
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
    public class Sprint4FxRateTests : IClassFixture<Sprint1ApiFactory>
    {
        private readonly Sprint1ApiFactory _factory;

        public Sprint4FxRateTests(Sprint1ApiFactory factory)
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

        private async Task<(BdcCompany activeBdc, AbokiFxUser activeUser, BdcCompany suspendedBdc, AbokiFxUser suspendedUser, AbokiFxUser adminUser)> SeedAsync()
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

            var activeBdc = new BdcCompany
            {
                Id = $"comp-s4a-{Guid.NewGuid()}",
                CompanyName = "Active FX BDC",
                OfficialEmail = $"s4a-{Guid.NewGuid()}@bdc.com",
                State = "Lagos",
                City = "VI",
                OnboardingStatus = OnboardingStatus.Approved,
                ApprovalStatus = ApprovalStatus.Approved,
                OperationalStatus = OperationalStatus.Active
            };
            var suspendedBdc = new BdcCompany
            {
                Id = $"comp-s4s-{Guid.NewGuid()}",
                CompanyName = "Suspended FX BDC",
                OfficialEmail = $"s4s-{Guid.NewGuid()}@bdc.com",
                State = "Lagos",
                City = "Ikeja",
                OnboardingStatus = OnboardingStatus.Approved,
                ApprovalStatus = ApprovalStatus.Approved,
                OperationalStatus = OperationalStatus.Suspended
            };
            context.BdcCompanies.AddRange(activeBdc, suspendedBdc);
            await context.SaveChangesAsync();

            var activeUser = new AbokiFxUser
            {
                UserName = $"bdc4a-{Guid.NewGuid()}@bdc.com",
                Email = $"bdc4a-{Guid.NewGuid()}@bdc.com",
                FirstName = "Active",
                LastName = "Bdc",
                EmailConfirmed = true,
                BdcCompanyId = activeBdc.Id
            };
            await userManager.CreateAsync(activeUser, "Test@1234");
            await userManager.AddToRoleAsync(activeUser, RoleConstants.BdcAdmin);

            var suspendedUser = new AbokiFxUser
            {
                UserName = $"bdc4s-{Guid.NewGuid()}@bdc.com",
                Email = $"bdc4s-{Guid.NewGuid()}@bdc.com",
                FirstName = "Suspended",
                LastName = "Bdc",
                EmailConfirmed = true,
                BdcCompanyId = suspendedBdc.Id
            };
            await userManager.CreateAsync(suspendedUser, "Test@1234");
            await userManager.AddToRoleAsync(suspendedUser, RoleConstants.BdcAdmin);

            var adminUser = new AbokiFxUser
            {
                UserName = $"adm4-{Guid.NewGuid()}@abokifx-bdc.com",
                Email = $"adm4-{Guid.NewGuid()}@abokifx-bdc.com",
                FirstName = "Rate",
                LastName = "Admin",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin@1234");
            await userManager.AddToRoleAsync(adminUser, RoleConstants.Admin);

            return (activeBdc, activeUser, suspendedBdc, suspendedUser, adminUser);
        }

        [Fact]
        public async Task Benchmark_Spread_Cap_History_And_Admin_Oversight_Work()
        {
            var (activeBdc, activeUser, _, suspendedUser, adminUser) = await SeedAsync();

            var activeClient = _factory.CreateClient();
            activeClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(activeUser.Id, activeUser.Email!, RoleConstants.BdcAdmin, activeBdc.Id));

            var suspendedClient = _factory.CreateClient();
            suspendedClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(suspendedUser.Id, suspendedUser.Email!, RoleConstants.BdcAdmin, "suspended-id"));

            var adminClient = _factory.CreateClient();
            adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(adminUser.Id, adminUser.Email!, RoleConstants.Admin));

            // 1. Admin sets benchmark rate to 1500.00
            var setBenchRes = await adminClient.PostAsJsonAsync("/api/bdc-admin/rates/benchmark", new SetBenchmarkRateDto
            {
                CurrencyPair = "USD/NGN",
                Rate = 1500.00m,
                Source = "CBN-NFEM"
            });
            Assert.Equal(HttpStatusCode.Created, setBenchRes.StatusCode);

            // 2. BDC retrieves benchmark
            var getBenchRes = await activeClient.GetAsync("/api/bdc-rates/benchmark?currencyPair=USD/NGN");
            Assert.Equal(HttpStatusCode.OK, getBenchRes.StatusCode);

            // 3. Rate exceeding 1% cap (1530 = +2%) is rejected
            var exceedRes = await activeClient.PostAsJsonAsync("/api/bdc-rates/publish", new ProposeFxRateDto
            {
                CurrencyPair = "USD/NGN",
                ProposedRate = 1530.00m,
                IdempotencyKey = Guid.NewGuid().ToString()
            });
            Assert.Equal(HttpStatusCode.BadRequest, exceedRes.StatusCode);

            // 4. Suspended BDC cannot publish
            var suspRes = await suspendedClient.PostAsJsonAsync("/api/bdc-rates/publish", new ProposeFxRateDto
            {
                CurrencyPair = "USD/NGN",
                ProposedRate = 1510.00m,
                IdempotencyKey = Guid.NewGuid().ToString()
            });
            Assert.Equal(HttpStatusCode.Forbidden, suspRes.StatusCode);

            // 5. Compliant rate (1515 = +1.00%) succeeds
            var pubRes = await activeClient.PostAsJsonAsync("/api/bdc-rates/publish", new ProposeFxRateDto
            {
                CurrencyPair = "USD/NGN",
                ProposedRate = 1515.00m,
                IdempotencyKey = Guid.NewGuid().ToString()
            });
            Assert.Equal(HttpStatusCode.Created, pubRes.StatusCode);
            var pubBody = await pubRes.Content.ReadFromJsonAsync<ResponseDto<BdcFxRateDto>>();
            Assert.Equal(1.0000m, pubBody!.Data!.SpreadPercentage);

            // 6. Admin retrieves global rates & intervenes
            var globalRes = await adminClient.GetAsync("/api/bdc-admin/rates/global");
            Assert.Equal(HttpStatusCode.OK, globalRes.StatusCode);

            var interveneRes = await adminClient.PostAsJsonAsync($"/api/bdc-admin/rates/{pubBody.Data.Id}/intervene",
                new AdminRateInterventionDto { Reason = "Routine oversight check" });
            Assert.Equal(HttpStatusCode.OK, interveneRes.StatusCode);

            // 7. History retains records
            var histRes = await activeClient.GetAsync("/api/bdc-rates/history?currencyPair=USD/NGN");
            Assert.Equal(HttpStatusCode.OK, histRes.StatusCode);
            var histBody = await histRes.Content.ReadFromJsonAsync<ResponseDto<List<BdcFxRateHistory>>>();
            Assert.True(histBody!.Data!.Count >= 2);
        }
    }
}
