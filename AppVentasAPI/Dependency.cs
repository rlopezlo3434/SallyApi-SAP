using AppVentasAPI.Interfaces;
using AppVentasAPI.Services;
using AppVentasAPI.Integrations.Email;
using AppVentasAPI.Integrations.SAP;
using AppVentasAPI.Integrations.SAP.MasterData;
using Microsoft.Extensions.Options;
using AppVentasAPI.Integrations.SAP.Orders;
using AppVentasAPI.Integrations.SAP.ServiceLayer;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace AppVentasAPI
{
    public static class Dependency
    {
        /// <summary>
        /// Registra servicios, integraciones y opciones del proyecto en un único lugar.
        /// </summary>
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<IClienteService, ClienteService>();
            services.AddScoped<ICondicionPagoService, CondicionPagoService>();
            services.AddScoped<IVendedorService, VendedorService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<IPedidoService, PedidoService>();
            services.AddScoped<IListaPrecioService, ListaPrecioService>();
            services.AddScoped<IAgenciaService, AgenciaService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ISapSyncService, SapSyncService>();
            services.AddScoped<IPrePedidoSapService, PrePedidoSapService>();
            services.AddScoped<ISapClient, SapClient>();
            services.AddScoped<SAPCaller>();
            services.AddHttpClient<SAPCaller>();

            services.AddOptions<SapMasterDataSettings>()
                .Bind(configuration.GetSection(SapMasterDataSettings.SectionName))
                .Validate(
                    settings => Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out _),
                    "SapMasterData:BaseUrl no es válida.")
                .Validate(
                    settings => settings.TimeoutSeconds is >= 1 and <= 120,
                    "SapMasterData:TimeoutSeconds debe estar entre 1 y 120.")
                .ValidateOnStart();

            services.AddHttpClient<ISapMasterDataService, SapMasterDataService>(
                (serviceProvider, httpClient) =>
                {
                    SapMasterDataSettings settings = serviceProvider
                        .GetRequiredService<IOptions<SapMasterDataSettings>>()
                        .Value;
                    string baseUrl = settings.BaseUrl.EndsWith("/")
                        ? settings.BaseUrl
                        : $"{settings.BaseUrl}/";

                    httpClient.BaseAddress = new Uri(baseUrl);
                    httpClient.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
                });

            services.AddOptions<SapSettings>()
                .Bind(configuration.GetSection(SapSettings.SectionName))
                .Validate(settings => Uri.TryCreate(settings.ServiceLayerUrl, UriKind.Absolute, out _), "Sap:ServiceLayerUrl no es válida.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.CompanyDatabase), "Sap:CompanyDatabase es obligatorio.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.Username), "Sap:Username es obligatorio.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.Password), "Sap:Password es obligatorio.")
                .ValidateOnStart();

            services.AddOptions<SapOrderSettings>()
                .Bind(configuration.GetSection(SapOrderSettings.SectionName))
                .Validate(settings => Uri.TryCreate(settings.ServiceLayerUrl, UriKind.Absolute, out _), "SapOrders:ServiceLayerUrl no es valida.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.CompanyDatabase), "SapOrders:CompanyDatabase es obligatorio.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.Username), "SapOrders:Username es obligatorio.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.Password), "SapOrders:Password es obligatorio.")
                .Validate(settings => settings.TimeoutSeconds is >= 1 and <= 300, "SapOrders:TimeoutSeconds debe estar entre 1 y 300.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.Endpoints.Login), "SapOrders:Endpoints:Login es obligatorio.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.Endpoints.Orders), "SapOrders:Endpoints:Orders es obligatorio.")
                .ValidateOnStart();

            services.AddSingleton<CookieContainer>();
            services.AddSingleton<ISapConnectionFactory, SapConnectionFactory>();
            services.AddHttpClient("SapOrdersServiceLayer", (serviceProvider, httpClient) =>
            {
                SapOrderSettings settings = serviceProvider
                    .GetRequiredService<IOptions<SapOrderSettings>>()
                    .Value;
                httpClient.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
            })
            .ConfigurePrimaryHttpMessageHandler(serviceProvider =>
            {
                SapOrderSettings settings = serviceProvider
                    .GetRequiredService<IOptions<SapOrderSettings>>()
                    .Value;
                return new HttpClientHandler
                {
                    CookieContainer = serviceProvider.GetRequiredService<CookieContainer>(),
                    UseCookies = true,
                    ServerCertificateCustomValidationCallback =
                        CreateSapCertificateValidationCallback(settings),
                };
            });

            services.AddSingleton<ISapSessionManager>(serviceProvider =>
                new SapSessionManager(
                    serviceProvider.GetRequiredService<IHttpClientFactory>()
                        .CreateClient("SapOrdersServiceLayer"),
                    serviceProvider.GetRequiredService<ISapConnectionFactory>(),
                    serviceProvider.GetRequiredService<IOptions<SapOrderSettings>>(),
                    serviceProvider.GetRequiredService<ILogger<SapSessionManager>>()));

            services.AddScoped<ISapOrderService>(serviceProvider =>
                new SapOrderService(
                    serviceProvider.GetRequiredService<IHttpClientFactory>()
                        .CreateClient("SapOrdersServiceLayer"),
                    serviceProvider.GetRequiredService<ISapSessionManager>(),
                    serviceProvider.GetRequiredService<ISapConnectionFactory>(),
                    serviceProvider.GetRequiredService<Data.Context.AppVentasSapDbContext>(),
                    serviceProvider.GetRequiredService<IOptions<SapOrderSettings>>(),
                    serviceProvider.GetRequiredService<ILogger<SapOrderService>>()));

            services.AddOptions<EmailSettings>()
                .Bind(configuration.GetSection(EmailSettings.SectionName))
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.Host), "NewEmailSettings:Host es obligatorio.")
                .Validate(settings => settings.Port > 0, "NewEmailSettings:Port debe ser válido.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.From.User), "NewEmailSettings:From:User es obligatorio.")
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.From.Password), "NewEmailSettings:From:Password es obligatorio.")
                .ValidateOnStart();

            return services;
        }

        private static Func<HttpRequestMessage, X509Certificate2?, X509Chain?, SslPolicyErrors, bool>?
            CreateSapCertificateValidationCallback(SapOrderSettings settings)
        {
            if (!settings.TrustServerCertificate) return null;

            string? sapHost = Uri.TryCreate(
                settings.ServiceLayerUrl,
                UriKind.Absolute,
                out Uri? sapUri)
                    ? sapUri.Host
                    : null;

            return (request, certificate, chain, errors) =>
                errors == SslPolicyErrors.None
                || request.RequestUri is not null
                    && !string.IsNullOrWhiteSpace(sapHost)
                    && string.Equals(
                        request.RequestUri.Host,
                        sapHost,
                        StringComparison.OrdinalIgnoreCase);
        }
    }
}
