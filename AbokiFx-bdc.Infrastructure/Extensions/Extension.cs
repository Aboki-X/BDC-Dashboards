using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Services;
using AbokiFx_bdc.Domain.Constants;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using AbokiFx_bdc.Infrastructure.Persistence.Repositories;
using AbokiFx_bdc.SharedKernel.Utilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using System.Text;

namespace AbokiFx_bdc.Infrastructure.Extensions
{
    public static class Extension
    {
        public static void AddDataBaseServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<AbokiFxContext>(options =>
                options.UseMySql(
                    connectionString,
                    new MySqlServerVersion(new Version(8, 0, 36)),
                    b => b.MigrationsAssembly("AbokiFx-bdc.Infrastructure")));
        }

        public static void AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentity<AbokiFxUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedEmail = true;
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddEntityFrameworkStores<AbokiFxContext>()
            .AddDefaultTokenProviders();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["jwtSettings:ValidIssuer"],
                    ValidAudience = configuration["jwtSettings:ValidAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["jwtSettings:Secret"] ?? "DefaultSuperSecretKeyForDevelopmentPurposesOnly123456"))
                };
            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("BdcUserPolicy", policy =>
                    policy.RequireRole(RoleConstants.BdcAdmin, RoleConstants.BdcStaff));
                options.AddPolicy("BdcAdminPolicy", policy =>
                    policy.RequireRole(RoleConstants.BdcAdmin));
                options.AddPolicy("PlatformAdminPolicy", policy =>
                    policy.RequireRole(RoleConstants.Admin));
            });
        }

        public static void AddApplicationServices(this IServiceCollection services, IConfiguration? configuration = null)
        {
            services.AddMemoryCache();
            services.AddHttpContextAccessor();

            if (configuration != null)
            {
                services.Configure<AbokiFx_bdc.Application.Configs.ZeptoMailConfig>(configuration.GetSection("ZeptoMail"));
            }

            // Unit of Work + Repositories
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAuthRepository, AuthRepository>();

            // Application services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IBdcCompanyService, BdcCompanyService>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<ICurrentTenantService, CurrentTenantService>();
            services.AddScoped<IAnchorApiService, AbokiFx_bdc.Infrastructure.Integrations.Anchor.AnchorSandboxService>();
            services.AddScoped<ILedgerService, LedgerService>();
            services.AddScoped<IFinancialAccountService, FinancialAccountService>();
            services.AddScoped<IFxRateService, FxRateService>();
            services.AddScoped<ISalesAndPickupService, SalesAndPickupService>();
        }

        public static IHostBuilder UseSerilogLogging(this IHostBuilder builder)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Information()
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithEnvironmentUserName()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day,
                    fileSizeLimitBytes: 10 * 1024 * 1024,
                    retainedFileCountLimit: 7,
                    rollOnFileSizeLimit: true,
                    shared: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1))
                .CreateLogger();

            return builder.UseSerilog(Log.Logger, dispose: true);
        }

        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
                RoleConstants.Admin,
                RoleConstants.User,
                RoleConstants.Customer,
                RoleConstants.Staff,
                RoleConstants.Stakeholder,
                RoleConstants.BdcAdmin,
                RoleConstants.BdcStaff
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        public static async Task SeedAdminAsync(
            UserManager<AbokiFxUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AbokiFxContext context)
        {
            const string adminEmail = "admin@abokifx-bdc.com";
            const string password = "Admin@1234";
            const string adminRole = RoleConstants.Admin;

            if (!await roleManager.RoleExistsAsync(adminRole))
                await roleManager.CreateAsync(new IdentityRole(adminRole));

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new AbokiFxUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, password);
                if (!result.Succeeded)
                    throw new Exception("Failed to create admin user: " + string.Join(", ", result.Errors.Select(e => e.Description)));

                await userManager.AddToRoleAsync(adminUser, adminRole);
            }
        }
    }
}
