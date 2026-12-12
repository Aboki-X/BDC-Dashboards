using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Extensions;
using AbokiFx_bdc.Infrastructure.Integrations;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using AbokiFx_bdc.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;

try
{

    var builder = WebApplication.CreateBuilder(args);

    // ─── Logging ────────────────────────────────────────────────────────────────
    builder.Host.UseSerilogLogging();

    // ─── Controllers ────────────────────────────────────────────────────────────
    builder.Services.AddControllers();

    // ─── Swagger / OpenAPI ──────────────────────────────────────────────────────
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "AbokiFX BDC API",
            Version = "v1",
            Description = "Bureau De Change (BDC) tenant registration and management API"
        });
        
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme. Enter: Bearer {token}",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                },
                Array.Empty<string>()
            }
        });
    });

    // ─── Database ───────────────────────────────────────────────────────────────
    builder.Services.AddDataBaseServices(builder.Configuration);

    // ─── Identity + JWT ─────────────────────────────────────────────────────────
    builder.Services.AddIdentityServices(builder.Configuration);

    // ─── Application Services ───────────────────────────────────────────────────
    builder.Services.AddApplicationServices(builder.Configuration);

    // ─── External REST Clients (Paystack, Qore, SudoAfrica, etc.) ───────────────
    // builder.Services.AddRestEaseClients(builder.Configuration);

    // ─── CORS ───────────────────────────────────────────────────────────────────
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
    });

    // ─────────────────────────────────────────────────────────────────────────────

    var app = builder.Build();

    // ─── Seed Database ───────────────────────────────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<AbokiFxContext>();
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
        {
            try
            {
                await context.Database.MigrateAsync();
            }
            catch (Exception migEx) when (migEx.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogWarning(migEx, "Skipping migration because tables already exist.");
            }
        }

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<AbokiFxUser>>();
            await Extension.SeedRoles(roleManager);
            await Extension.SeedAdminAsync(userManager, roleManager, context);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AbokiFX BDC API v1");
    });


    app.UseHttpsRedirection();
    app.UseMiddleware<GlobalExceptionMiddleware>();
    app.UseCors("AllowAll");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }