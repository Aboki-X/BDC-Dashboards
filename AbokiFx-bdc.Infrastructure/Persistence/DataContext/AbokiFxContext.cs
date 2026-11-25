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
        public DbSet<VerificationCode> VerificationCodes { get; set; }
        public DbSet<NigeriaState> NigeriaStates { get; set; }
        public DbSet<NigeriaLga> NigeriaLgas { get; set; }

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

            // Verification Code configuration
            builder.Entity<VerificationCode>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
                entity.HasIndex(e => new { e.Email, e.Purpose });
            });

            // Nigeria States & LGAs
            builder.Entity<NigeriaState>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
                entity.HasIndex(e => e.Name).IsUnique();

                entity.HasMany(e => e.Lgas)
                    .WithOne(l => l.State)
                    .HasForeignKey(l => l.StateId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<NigeriaLga>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
                entity.HasIndex(e => new { e.StateId, e.Name });
            });

            // Wallet configuration
            builder.Entity<Wallet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Balance).HasPrecision(18, 4);
                entity.HasIndex(e => new { e.UserId, e.Currency }).IsUnique();

                entity.HasOne(w => w.User)
                    .WithMany(u => u.Wallets)
                    .HasForeignKey(w => w.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Transaction configuration
            builder.Entity<Transaction>(entity =>
            {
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
                new NigeriaState { Id = 1, Name = "Abia", Code = "AB", Capital = "Umuahia" },
                new NigeriaState { Id = 2, Name = "Adamawa", Code = "AD", Capital = "Yola" },
                new NigeriaState { Id = 3, Name = "Akwa Ibom", Code = "AK", Capital = "Uyo" },
                new NigeriaState { Id = 4, Name = "Anambra", Code = "AN", Capital = "Awka" },
                new NigeriaState { Id = 5, Name = "Bauchi", Code = "BA", Capital = "Bauchi" },
                new NigeriaState { Id = 6, Name = "Bayelsa", Code = "BY", Capital = "Yenagoa" },
                new NigeriaState { Id = 7, Name = "Benue", Code = "BE", Capital = "Makurdi" },
                new NigeriaState { Id = 8, Name = "Borno", Code = "BO", Capital = "Maiduguri" },
                new NigeriaState { Id = 9, Name = "Cross River", Code = "CR", Capital = "Calabar" },
                new NigeriaState { Id = 10, Name = "Delta", Code = "DE", Capital = "Asaba" },
                new NigeriaState { Id = 11, Name = "Ebonyi", Code = "EB", Capital = "Abakaliki" },
                new NigeriaState { Id = 12, Name = "Edo", Code = "ED", Capital = "Benin City" },
                new NigeriaState { Id = 13, Name = "Ekiti", Code = "EK", Capital = "Ado-Ekiti" },
                new NigeriaState { Id = 14, Name = "Enugu", Code = "EN", Capital = "Enugu" },
                new NigeriaState { Id = 15, Name = "Federal Capital Territory", Code = "FC", Capital = "Abuja" },
                new NigeriaState { Id = 16, Name = "Gombe", Code = "GO", Capital = "Gombe" },
                new NigeriaState { Id = 17, Name = "Imo", Code = "IM", Capital = "Owerri" },
                new NigeriaState { Id = 18, Name = "Jigawa", Code = "JI", Capital = "Dutse" },
                new NigeriaState { Id = 19, Name = "Kaduna", Code = "KD", Capital = "Kaduna" },
                new NigeriaState { Id = 20, Name = "Kano", Code = "KN", Capital = "Kano" },
                new NigeriaState { Id = 21, Name = "Katsina", Code = "KT", Capital = "Katsina" },
                new NigeriaState { Id = 22, Name = "Kebbi", Code = "KE", Capital = "Birnin Kebbi" },
                new NigeriaState { Id = 23, Name = "Kogi", Code = "KO", Capital = "Lokoja" },
                new NigeriaState { Id = 24, Name = "Kwara", Code = "KW", Capital = "Ilorin" },
                new NigeriaState { Id = 25, Name = "Lagos", Code = "LA", Capital = "Ikeja" },
                new NigeriaState { Id = 26, Name = "Nasarawa", Code = "NA", Capital = "Lafia" },
                new NigeriaState { Id = 27, Name = "Niger", Code = "NI", Capital = "Minna" },
                new NigeriaState { Id = 28, Name = "Ogun", Code = "OG", Capital = "Abeokuta" },
                new NigeriaState { Id = 29, Name = "Ondo", Code = "ON", Capital = "Akure" },
                new NigeriaState { Id = 30, Name = "Osun", Code = "OS", Capital = "Osogbo" },
                new NigeriaState { Id = 31, Name = "Oyo", Code = "OY", Capital = "Ibadan" },
                new NigeriaState { Id = 32, Name = "Plateau", Code = "PL", Capital = "Jos" },
                new NigeriaState { Id = 33, Name = "Rivers", Code = "RI", Capital = "Port Harcourt" },
                new NigeriaState { Id = 34, Name = "Sokoto", Code = "SO", Capital = "Sokoto" },
                new NigeriaState { Id = 35, Name = "Taraba", Code = "TA", Capital = "Jalingo" },
                new NigeriaState { Id = 36, Name = "Yobe", Code = "YO", Capital = "Damaturu" },
                new NigeriaState { Id = 37, Name = "Zamfara", Code = "ZA", Capital = "Gusau" }
            };

            builder.Entity<NigeriaState>().HasData(states);
        }
    }
}
