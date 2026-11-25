using AbokiFx_bdc.Infrastructure.Integrations.ExchangeRate.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Paystack.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Paystack.Handlers;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Handlers;
using AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Monnify.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Monnify.Handlers;
using AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Handlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestEase.HttpClientFactory;

namespace AbokiFx_bdc.Infrastructure.Integrations
{
    public static class RestEaseConfiguration
    {
        public static IServiceCollection AddRestEaseClients(this IServiceCollection services, IConfiguration configuration)
        {
            var apiBaseUrl = configuration.GetValue<string>("PaystackSettings:BaseUrl");
            if (string.IsNullOrWhiteSpace(apiBaseUrl))
                throw new InvalidOperationException("API base URL is not configured.");


            var qoreBaseUrl = configuration.GetValue<string>("QoreSettings:BaseUrl");
            if (string.IsNullOrWhiteSpace(qoreBaseUrl))
                throw new InvalidOperationException("API base URL is not configured.");

            var exchangeRateBaseUrl = configuration.GetValue<string>("ExchangeRateApiSettings:BaseUrl");
            if(string.IsNullOrWhiteSpace(exchangeRateBaseUrl))
                throw new InvalidOperationException("API base URL is not configured.");

            var flutterwaveBaseUrl = configuration.GetValue<string>("FlutterwaveSettings:BaseUrl");
            if (string.IsNullOrWhiteSpace(flutterwaveBaseUrl))
                throw new InvalidOperationException("Flutterwave API base URL is not configured.");
            
            var monnifyBaseUrl = configuration.GetValue<string>("MonnifySettings:BaseUrl");
            if (string.IsNullOrWhiteSpace(monnifyBaseUrl))
                throw new InvalidOperationException("Monnify API base URL is not configured.");

            services.AddScoped<PaystackApiHandler>();
            services.AddScoped<PaystackLoggingHandler>();
            services.AddScoped<QoreTokenHandler>();
            services.AddScoped<QoreLoggingHandler>();
            services.AddScoped<MonnifyApiHandler>();


            services.AddRestEaseClient<IPaystackApi>(apiBaseUrl)
                .AddHttpMessageHandler<PaystackLoggingHandler>()
                .AddHttpMessageHandler<PaystackApiHandler>()
                .ConfigureHttpClient(client =>
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AbokiFx/1.0");
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            //Qore configuration
            services.AddRestEaseClient<IQoreApi>(qoreBaseUrl)
                .AddHttpMessageHandler<QoreLoggingHandler>()
                .AddHttpMessageHandler<QoreTokenHandler>()
                .ConfigureHttpClient(client =>
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AbokiFx/1.0");
                    client.Timeout = TimeSpan.FromSeconds(30);
                });


            services.AddRestEaseClient<IExchangeRateApi>(exchangeRateBaseUrl)
                .ConfigureHttpClient(client =>
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AbokiFx/1.0");
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            services.AddHttpClient("FlutterwaveToken")
              .ConfigurePrimaryHttpMessageHandler(() =>
              {
                  var handler = new HttpClientHandler();

                  handler.ServerCertificateCustomValidationCallback =
                      HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

                  return handler;
              });

            services
                .AddRestEaseClient<IFlutterwaveApi>(flutterwaveBaseUrl)
                .ConfigureHttpClient(client =>
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AbokiFx/1.0");
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            // Monnify token HttpClient (plain, no auth handler — used internally by MonnifyApiHandler)
            services.AddHttpClient("MonnifyToken")
                .ConfigureHttpClient(client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            // Monnify RestEase client (auth Bearer injected by MonnifyApiHandler)
            services
                .AddRestEaseClient<IMonnifyApi>(monnifyBaseUrl)
                .AddHttpMessageHandler<MonnifyApiHandler>()
                .ConfigureHttpClient(client =>
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AbokiFx/1.0");
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            var sudoAfricaBaseUrl = configuration.GetValue<string>("SudoAfricaSettings:BaseUrl");
            if (string.IsNullOrWhiteSpace(sudoAfricaBaseUrl))
                sudoAfricaBaseUrl = "https://api.sandbox.sudo.cards";

            services.AddScoped<SudoAfricaApiHandler>();
            services.AddScoped<SudoAfricaLoggingHandler>();

            services
                .AddRestEaseClient<ISudoAfricaApi>(sudoAfricaBaseUrl)
                .AddHttpMessageHandler<SudoAfricaLoggingHandler>()
                .AddHttpMessageHandler<SudoAfricaApiHandler>()
                .ConfigureHttpClient(client =>
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AbokiFx/1.0");
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            return services;
        }
    }
}
