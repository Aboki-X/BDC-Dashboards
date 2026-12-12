using AbokiFx_bdc.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AbokiFx_bdc.Infrastructure.Persistence.DataContext
{
    public class AbokiFxContext : IdentityDbContext<AbokiFxUser>
    {
        public AbokiFxContext(DbContextOptions<AbokiFxContext> options) : base(options)
        {
        }

        public DbSet<BdcCompany> BdcCompanies { get; set; }
        public DbSet<BdcDocument> BdcDocuments { get; set; }
        public DbSet<BdcBranch> BdcBranches { get; set; }
        public DbSet<BdcDirector> BdcDirectors { get; set; }
        public DbSet<BdcOnboardingHistory> BdcOnboardingHistories { get; set; }
        public DbSet<NigeriaState> NigeriaStates { get; set; }

        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<CurrencyPair> CurrencyPairs { get; set; }
        public DbSet<SavedAccount> SavedAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<UserActivityLog> UserActivityLogs { get; set; }
        public DbSet<PaystackApiLog> PaystackApiLogs { get; set; }
        public DbSet<QoreApiLog> QoreApiLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // BDC Identity tables
            builder.Entity<AbokiFxUser>().ToTable("AspNetBDCUsers");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>().ToTable("AspNetBDCRoles");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("AspNetBDCUserRoles");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("AspNetBDCUserClaims");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("AspNetBDCUserLogins");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("AspNetBDCRoleClaims");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("AspNetBDCUserTokens");

            // BDC-prefixed log tables
            builder.Entity<PaystackApiLog>().ToTable("BdcPaystackApiLogs");
            builder.Entity<QoreApiLog>().ToTable("BdcQoreApiLogs");
            builder.Entity<UserActivityLog>().ToTable("BdcUserActivityLogs");

            // BDC Company configuration
            builder.Entity<BdcCompany>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.OfficialEmail).IsRequired().HasMaxLength(256);
                entity.HasIndex(e => e.OfficialEmail).IsUnique();
                entity.HasIndex(e => e.CompanyName);
                entity.Property(e => e.State).IsRequired().HasMaxLength(100);
                entity.Property(e => e.City).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Town).HasMaxLength(100);
                entity.Property(e => e.Address).HasMaxLength(300);
                entity.Property(e => e.Tin).HasMaxLength(50);
                entity.Property(e => e.CacRegistrationNumber).HasMaxLength(50);

                entity.HasMany(e => e.Users)
                    .WithOne(u => u.BdcCompany)
                    .HasForeignKey(u => u.BdcCompanyId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(e => e.Documents)
                    .WithOne(d => d.BdcCompany)
                    .HasForeignKey(d => d.BdcCompanyId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Branches)
                    .WithOne(b => b.BdcCompany)
                    .HasForeignKey(b => b.BdcCompanyId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Directors)
                    .WithOne(d => d.BdcCompany)
                    .HasForeignKey(d => d.BdcCompanyId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.OnboardingHistories)
                    .WithOne(h => h.BdcCompany)
                    .HasForeignKey(h => h.BdcCompanyId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // BDC Branch configuration
            builder.Entity<BdcBranch>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BranchName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Address).IsRequired().HasMaxLength(300);
                entity.Property(e => e.State).IsRequired().HasMaxLength(100);
                entity.Property(e => e.City).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.BdcCompanyId);
            });

            // BDC Director configuration
            builder.Entity<BdcDirector>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.BvnLast4).HasMaxLength(4);
                entity.Property(e => e.NinLast4).HasMaxLength(4);
                entity.HasIndex(e => e.BdcCompanyId);
            });

            // BDC Onboarding History configuration
            builder.Entity<BdcOnboardingHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => new { e.BdcCompanyId, e.CreatedAt });
            });

            // BDC Document configuration
            builder.Entity<BdcDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DocumentName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.FileUrl).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.DocumentNumber).HasMaxLength(100);
                entity.HasIndex(e => new { e.BdcCompanyId, e.DocumentType });
            });

            // Nigeria States
            builder.Entity<NigeriaState>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Wallet configuration
            builder.Entity<Wallet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Balance).HasPrecision(18, 4);
                entity.Property(e => e.WalletNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(10);
                entity.Property(e => e.UserId).IsRequired(false);
                entity.Property(e => e.BdcCompanyId).IsRequired(false);

                entity.HasIndex(e => new { e.UserId, e.Currency });
                entity.HasIndex(e => new { e.BdcCompanyId, e.Currency });

                entity.HasOne(w => w.User)
                    .WithMany(u => u.Wallets)
                    .HasForeignKey(w => w.UserId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(w => w.BdcCompany)
                    .WithMany(c => c.Wallets)
                    .HasForeignKey(w => w.BdcCompanyId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Transaction configuration
            builder.Entity<Transaction>(entity =>
            {
                entity.ToTable("BdcTransactions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 4);
                entity.HasIndex(e => e.Reference).IsUnique();

                entity.HasOne(t => t.Wallet)
                    .WithMany(w => w.Transactions)
                    .HasForeignKey(t => t.WalletId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.User)
                    .WithMany(u => u.Transactions)
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Card configuration
            builder.Entity<Card>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(c => c.User)
                    .WithMany(u => u.Cards)
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // CurrencyPair configuration
            builder.Entity<CurrencyPair>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Rate).HasPrecision(18, 6);
                entity.HasOne(cp => cp.FromCurrency).WithMany().HasForeignKey(cp => cp.FromCurrencyId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(cp => cp.ToCurrency).WithMany().HasForeignKey(cp => cp.ToCurrencyId).OnDelete(DeleteBehavior.Restrict);
            });

            SeedNigeriaStates(builder);
        }

        private static void SeedNigeriaStates(ModelBuilder builder)
        {
            var states = new[]
            {
                new NigeriaState { Id = 15, Name = "Federal Capital Territory" },
                new NigeriaState { Id = 25, Name = "Lagos" }
            };

            builder.Entity<NigeriaState>().HasData(states);
        }
    }
}
