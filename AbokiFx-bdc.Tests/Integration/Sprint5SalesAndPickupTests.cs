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
    public class Sprint5SalesAndPickupTests : IClassFixture<Sprint1ApiFactory>
    {
        private readonly Sprint1ApiFactory _factory;

        public Sprint5SalesAndPickupTests(Sprint1ApiFactory factory)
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

        private async Task<(BdcCompany companyA, AbokiFxUser userA, BdcCompany companyB, AbokiFxUser userB)> SeedAsync()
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

            var companyA = new BdcCompany
            {
                Id = $"comp-s5a-{Guid.NewGuid()}",
                CompanyName = "Sprint5 Alpha BDC",
                OfficialEmail = $"s5a-{Guid.NewGuid()}@bdc.com",
                State = "Lagos",
                City = "VI",
                OnboardingStatus = OnboardingStatus.Approved,
                ApprovalStatus = ApprovalStatus.Approved,
                OperationalStatus = OperationalStatus.Active
            };
            var companyB = new BdcCompany
            {
                Id = $"comp-s5b-{Guid.NewGuid()}",
                CompanyName = "Sprint5 Beta BDC",
                OfficialEmail = $"s5b-{Guid.NewGuid()}@bdc.com",
                State = "Abuja",
                City = "Wuse",
                OnboardingStatus = OnboardingStatus.Approved,
                ApprovalStatus = ApprovalStatus.Approved,
                OperationalStatus = OperationalStatus.Active
            };
            context.BdcCompanies.AddRange(companyA, companyB);

            var userA = new AbokiFxUser
            {
                UserName = $"bdc5a-{Guid.NewGuid()}@bdc.com",
                Email = $"bdc5a-{Guid.NewGuid()}@bdc.com",
                FirstName = "Alpha",
                LastName = "Bdc",
                EmailConfirmed = true,
                BdcCompanyId = companyA.Id
            };
            await userManager.CreateAsync(userA, "Test@1234");
            await userManager.AddToRoleAsync(userA, RoleConstants.BdcAdmin);

            var userB = new AbokiFxUser
            {
                UserName = $"bdc5b-{Guid.NewGuid()}@bdc.com",
                Email = $"bdc5b-{Guid.NewGuid()}@bdc.com",
                FirstName = "Beta",
                LastName = "Bdc",
                EmailConfirmed = true,
                BdcCompanyId = companyB.Id
            };
            await userManager.CreateAsync(userB, "Test@1234");
            await userManager.AddToRoleAsync(userB, RoleConstants.BdcAdmin);

            var walletB = new Wallet { BdcCompanyId = companyB.Id, WalletNumber = "9999999999", Currency = "NGN" };
            context.Wallets.Add(walletB);
            context.Transactions.Add(new Transaction
            {
                WalletId = walletB.Id,
                UserId = userB.Id,
                BdcCompanyId = companyB.Id,
                Amount = 1500000m,
                Currency = "NGN",
                Type = TransactionType.Credit,
                Status = Status.Completed,
                Reference = $"TX-BETA-{Guid.NewGuid():N}"[..16]
            });
            await context.SaveChangesAsync();

            return (companyA, userA, companyB, userB);
        }

        [Fact]
        public async Task Cash_Pickup_Validation_Release_Idempotency_And_Tenant_Isolation_Work()
        {
            var (companyA, userA, companyB, userB) = await SeedAsync();

            var clientA = _factory.CreateClient();
            clientA.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(userA.Id, userA.Email!, RoleConstants.BdcAdmin, companyA.Id));

            var clientB = _factory.CreateClient();
            clientB.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(userB.Id, userB.Email!, RoleConstants.BdcAdmin, companyB.Id));

            // 1. BDC A cannot see BDC B's transactions
            var txResA = await clientA.GetAsync("/api/bdc-sales/transactions");
            Assert.Equal(HttpStatusCode.OK, txResA.StatusCode);
            var txBodyA = await txResA.Content.ReadFromJsonAsync<ResponseDto<List<TransactionDto>>>();
            Assert.DoesNotContain(txBodyA!.Data!, t => t.BdcCompanyId == companyB.Id);

            // 2. BDC A creates a cash pick-up request
            var createRes = await clientA.PostAsJsonAsync("/api/bdc-sales/pickups", new CreateCashPickupDto
            {
                TransactionReference = $"SALE-{Guid.NewGuid():N}"[..16],
                Amount = 5000m,
                Currency = "USD",
                ExpiryMinutes = 60
            });
            Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);
            var created = (await createRes.Content.ReadFromJsonAsync<ResponseDto<CashPickupCreatedDto>>())!.Data!;
            Assert.False(string.IsNullOrEmpty(created.PickupCode));

            // 3. BDC B cannot validate/release BDC A's pick-up
            var crossRes = await clientB.PostAsJsonAsync($"/api/bdc-sales/pickups/{created.Id}/validate-release",
                new ValidateAndReleasePickupDto { PickupCode = created.PickupCode, IdempotencyKey = Guid.NewGuid().ToString() });
            Assert.Equal(HttpStatusCode.NotFound, crossRes.StatusCode);

            // 4. Invalid code is rejected
            var badCodeRes = await clientA.PostAsJsonAsync($"/api/bdc-sales/pickups/{created.Id}/validate-release",
                new ValidateAndReleasePickupDto { PickupCode = "WRONGCODE123", IdempotencyKey = Guid.NewGuid().ToString() });
            Assert.Equal(HttpStatusCode.BadRequest, badCodeRes.StatusCode);

            // 5. Valid code succeeds & creates ledger journal
            var relKey = Guid.NewGuid().ToString();
            var okRes = await clientA.PostAsJsonAsync($"/api/bdc-sales/pickups/{created.Id}/validate-release",
                new ValidateAndReleasePickupDto { PickupCode = created.PickupCode, IdempotencyKey = relKey });
            Assert.Equal(HttpStatusCode.OK, okRes.StatusCode);
            var okBody = (await okRes.Content.ReadFromJsonAsync<ResponseDto<CashPickupDto>>())!.Data!;
            Assert.Equal(CashPickupStatus.Released, okBody.Status);
            Assert.True(okBody.IsConsumed);
            Assert.False(string.IsNullOrEmpty(okBody.LedgerJournalId));

            // 6. Idempotent retry returns same release
            var idempRes = await clientA.PostAsJsonAsync($"/api/bdc-sales/pickups/{created.Id}/validate-release",
                new ValidateAndReleasePickupDto { PickupCode = created.PickupCode, IdempotencyKey = relKey });
            Assert.Equal(HttpStatusCode.OK, idempRes.StatusCode);

            // 7. Reusing consumed code with a new idempotency key is rejected
            var reuseRes = await clientA.PostAsJsonAsync($"/api/bdc-sales/pickups/{created.Id}/validate-release",
                new ValidateAndReleasePickupDto { PickupCode = created.PickupCode, IdempotencyKey = Guid.NewGuid().ToString() });
            Assert.Equal(HttpStatusCode.BadRequest, reuseRes.StatusCode);
        }
    }
}
