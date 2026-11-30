using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using AbokiFx_bdc.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AbokiFx_bdc.Tests.Repositories
{
    public class RepositoryTests
    {
        private static AbokiFxContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AbokiFxContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new AbokiFxContext(options);
        }

        [Fact]
        public async Task BdcCompanyRepository_AddAndCheckExists_WorksCorrectly()
        {
            using var context = CreateInMemoryContext();
            var repo = new BdcCompanyRepository(context);

            var company = new BdcCompany
            {
                CompanyName = "Alpha BDC",
                OfficialEmail = "alpha@bdc.com",
                State = "Lagos",
                City = "Ikeja"
            };

            await repo.AddAsync(company);
            await context.SaveChangesAsync();

            Assert.True(await repo.ExistsByEmailAsync("alpha@bdc.com"));
            Assert.True(await repo.ExistsByNameAsync("Alpha BDC"));
            Assert.False(await repo.ExistsByEmailAsync("other@bdc.com"));
        }

        [Fact]
        public async Task WalletRepository_CompanyWalletWithoutUserId_CanBeSavedAndQueried()
        {
            using var context = CreateInMemoryContext();
            var repo = new WalletRepository(context);

            var wallet = new Wallet
            {
                UserId = null,
                BdcCompanyId = "company-123",
                WalletNumber = "ABK1234567890",
                Currency = "NGN",
                WalletType = WalletType.Both,
                Balance = 0m
            };

            await repo.AddAsync(wallet);
            await context.SaveChangesAsync();

            var saved = await context.Wallets.FirstOrDefaultAsync(w => w.BdcCompanyId == "company-123");
            Assert.NotNull(saved);
            Assert.Null(saved!.UserId);
            Assert.Equal("NGN", saved.Currency);
        }

        [Fact]
        public async Task NigeriaLocationRepository_GetAllStatesAndByName_ReturnsConfiguredStates()
        {
            using var context = CreateInMemoryContext();
            context.NigeriaStates.AddRange(
                new NigeriaState { Id = 15, Name = "Federal Capital Territory" },
                new NigeriaState { Id = 25, Name = "Lagos" }
            );
            await context.SaveChangesAsync();

            var repo = new NigeriaLocationRepository(context);

            var all = await repo.GetAllStatesAsync();
            var lagos = await repo.GetStateByNameAsync("lagos");

            Assert.Equal(2, all.Count);
            Assert.NotNull(lagos);
            Assert.Equal("Lagos", lagos!.Name);
        }
    }
}
