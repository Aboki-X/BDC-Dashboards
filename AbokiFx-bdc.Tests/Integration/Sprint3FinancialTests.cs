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
    public class Sprint3FinancialTests : IClassFixture<Sprint1ApiFactory>
    {
        private readonly Sprint1ApiFactory _factory;

        public Sprint3FinancialTests(Sprint1ApiFactory factory)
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

        private async Task<(BdcCompany companyA, AbokiFxUser userA, AbokiFxUser adminUser)> SeedAsync()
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
                Id = $"comp-s3-{Guid.NewGuid()}",
                CompanyName = "Sprint3 BDC Ltd",
                OfficialEmail = $"s3-{Guid.NewGuid()}@bdc.com",
                State = "Lagos",
                City = "VI",
                OnboardingStatus = OnboardingStatus.Approved,
                ApprovalStatus = ApprovalStatus.Approved,
                OperationalStatus = OperationalStatus.Active
            };
            context.BdcCompanies.Add(companyA);
            await context.SaveChangesAsync();

            var userA = new AbokiFxUser
            {
                UserName = $"bdc3-{Guid.NewGuid()}@bdc.com",
                Email = $"bdc3-{Guid.NewGuid()}@bdc.com",
                FirstName = "Fin",
                LastName = "Bdc",
                EmailConfirmed = true,
                BdcCompanyId = companyA.Id
            };
            await userManager.CreateAsync(userA, "Test@1234");
            await userManager.AddToRoleAsync(userA, RoleConstants.BdcAdmin);

            var adminUser = new AbokiFxUser
            {
                UserName = $"adm3-{Guid.NewGuid()}@abokifx-bdc.com",
                Email = $"adm3-{Guid.NewGuid()}@abokifx-bdc.com",
                FirstName = "Fin",
                LastName = "Admin",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin@1234");
            await userManager.AddToRoleAsync(adminUser, RoleConstants.Admin);

            return (companyA, userA, adminUser);
        }

        [Fact]
        public async Task Ngn_Collection_Account_Provisioning_Is_Idempotent()
        {
            var (companyA, userA, _) = await SeedAsync();
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(userA.Id, userA.Email!, RoleConstants.BdcAdmin, companyA.Id));

            var res1 = await client.PostAsync("/api/bdc-finance/ngn-account/provision", null);
            Assert.Equal(HttpStatusCode.Created, res1.StatusCode);
            var body1 = await res1.Content.ReadFromJsonAsync<ResponseDto<Wallet>>();

            // Retry must return existing account without creating a duplicate
            var res2 = await client.PostAsync("/api/bdc-finance/ngn-account/provision", null);
            Assert.Equal(HttpStatusCode.OK, res2.StatusCode);
            var body2 = await res2.Content.ReadFromJsonAsync<ResponseDto<Wallet>>();

            Assert.Equal(body1!.Data!.Id, body2!.Data!.Id);
            Assert.Equal(body1.Data.AccountNumber, body2.Data.AccountNumber);
        }

        [Fact]
        public async Task Master_Float_And_Usd_Allocation_Enforce_Balance_Idempotency_And_Auth()
        {
            var (companyA, userA, adminUser) = await SeedAsync();
            var bdcClient = _factory.CreateClient();
            bdcClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(userA.Id, userA.Email!, RoleConstants.BdcAdmin, companyA.Id));

            var adminClient = _factory.CreateClient();
            adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                GenerateTestJwt(adminUser.Id, adminUser.Email!, RoleConstants.Admin));

            // BDC user cannot allocate liquidity (403)
            var unauthAlloc = await bdcClient.PostAsJsonAsync("/api/bdc-admin/finance/allocations", new AllocateUsdLiquidityDto
            {
                BdcCompanyId = companyA.Id,
                AmountUsd = 1000m,
                IdempotencyKey = Guid.NewGuid().ToString()
            });
            Assert.Equal(HttpStatusCode.Forbidden, unauthAlloc.StatusCode);

            // Fund master float
            var fundRes = await adminClient.PostAsJsonAsync("/api/bdc-admin/finance/master-float/fund", new FundMasterFloatDto
            {
                AmountUsd = 50000m,
                IdempotencyKey = $"fund-{Guid.NewGuid()}",
                Notes = "Initial float"
            });
            Assert.Equal(HttpStatusCode.OK, fundRes.StatusCode);

            // Allocation exceeding float is rejected
            var exceedRes = await adminClient.PostAsJsonAsync("/api/bdc-admin/finance/allocations", new AllocateUsdLiquidityDto
            {
                BdcCompanyId = companyA.Id,
                AmountUsd = 999999m,
                IdempotencyKey = $"exceed-{Guid.NewGuid()}"
            });
            Assert.Equal(HttpStatusCode.BadRequest, exceedRes.StatusCode);

            // Valid allocation succeeds and is idempotent
            var idempKey = $"alloc-{Guid.NewGuid()}";
            var allocRes1 = await adminClient.PostAsJsonAsync("/api/bdc-admin/finance/allocations", new AllocateUsdLiquidityDto
            {
                BdcCompanyId = companyA.Id,
                AmountUsd = 10000m,
                IdempotencyKey = idempKey,
                Notes = "Tranche 1"
            });
            Assert.Equal(HttpStatusCode.Created, allocRes1.StatusCode);

            var allocRes2 = await adminClient.PostAsJsonAsync("/api/bdc-admin/finance/allocations", new AllocateUsdLiquidityDto
            {
                BdcCompanyId = companyA.Id,
                AmountUsd = 10000m,
                IdempotencyKey = idempKey,
                Notes = "Tranche 1 retry"
            });
            Assert.Equal(HttpStatusCode.OK, allocRes2.StatusCode);

            // BDC retrieves own USD allocation
            var ownAllocRes = await bdcClient.GetAsync("/api/bdc-finance/usd-allocation");
            Assert.Equal(HttpStatusCode.OK, ownAllocRes.StatusCode);
            var ownAllocBody = await ownAllocRes.Content.ReadFromJsonAsync<ResponseDto<BdcUsdAllocation>>();
            Assert.Equal(10000m, ownAllocBody!.Data!.AllocatedUsd);
            Assert.Equal(10000m, ownAllocBody.Data.AvailableUsd);
        }

        [Fact]
        public async Task Ledger_Rejects_Unbalanced_Journal_And_Supports_Reversal()
        {
            using var scope = _factory.Services.CreateScope();
            var ledger = scope.ServiceProvider.GetRequiredService<ILedgerService>();

            var acc1 = await ledger.GetOrCreateAccountAsync($"TEST-A-{Guid.NewGuid():N}"[..16], "Test Asset", LedgerAccountType.Asset, "NGN");
            var acc2 = await ledger.GetOrCreateAccountAsync($"TEST-L-{Guid.NewGuid():N}"[..16], "Test Liability", LedgerAccountType.Liability, "NGN");

            var unbalanced = await ledger.PostJournalAsync(new PostJournalRequest
            {
                IdempotencyKey = Guid.NewGuid().ToString(),
                Description = "Unbalanced",
                Currency = "NGN",
                Lines = new List<LedgerPostingLine>
                {
                    new() { LedgerAccountId = acc1.Id, EntryType = LedgerEntryType.Debit, Amount = 100m },
                    new() { LedgerAccountId = acc2.Id, EntryType = LedgerEntryType.Credit, Amount = 90m }
                }
            });
            Assert.False(unbalanced.IsSuccess);
            Assert.Equal(400, unbalanced.Code);

            var balanced = await ledger.PostJournalAsync(new PostJournalRequest
            {
                IdempotencyKey = Guid.NewGuid().ToString(),
                Description = "Balanced",
                Currency = "NGN",
                Lines = new List<LedgerPostingLine>
                {
                    new() { LedgerAccountId = acc1.Id, EntryType = LedgerEntryType.Debit, Amount = 100m },
                    new() { LedgerAccountId = acc2.Id, EntryType = LedgerEntryType.Credit, Amount = 100m }
                }
            });
            Assert.True(balanced.IsSuccess);

            var reversal = await ledger.ReverseJournalAsync(balanced.Data!.Id, "admin-1", "Correction", Guid.NewGuid().ToString());
            Assert.True(reversal.IsSuccess);
            Assert.Equal(balanced.Data.Id, reversal.Data!.ReversalOfJournalId);
        }
    }
}
