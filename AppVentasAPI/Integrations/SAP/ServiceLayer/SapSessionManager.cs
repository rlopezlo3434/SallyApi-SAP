using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using AppVentasAPI.Integrations.SAP.Orders;

namespace AppVentasAPI.Integrations.SAP.ServiceLayer
{
    public sealed class SapSessionManager : ISapSessionManager
    {
        private static readonly JsonSerializerOptions SapJsonOptions = new()
        {
            PropertyNamingPolicy = null,
        };

        private readonly HttpClient _httpClient;
        private readonly ISapConnectionFactory _connectionFactory;
        private readonly SapOrderSettings _settings;
        private readonly SemaphoreSlim _loginLock = new(1, 1);
        private readonly ILogger<SapSessionManager> _logger;
        private volatile bool _hasSession;

        public SapSessionManager(
            HttpClient httpClient,
            ISapConnectionFactory connectionFactory,
            IOptions<SapOrderSettings> options,
            ILogger<SapSessionManager> logger)
        {
            _httpClient = httpClient;
            _connectionFactory = connectionFactory;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task EnsureSessionAsync(CancellationToken cancellationToken)
        {
            if (_hasSession) return;

            await _loginLock.WaitAsync(cancellationToken);
            try
            {
                if (_hasSession) return;

                var request = new SapLoginRequest
                {
                    CompanyDb = _settings.CompanyDatabase,
                    UserName = _settings.Username,
                    Password = _settings.Password,
                    Language = _settings.Language,
                };
                var stopwatch = Stopwatch.StartNew();
                using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
                    _connectionFactory.CreateEndpoint(_settings.Endpoints.Login),
                    request,
                    SapJsonOptions,
                    cancellationToken);
                stopwatch.Stop();

                _logger.LogInformation(
                    "Login SAP finalizado. StatusCode: {StatusCode}. DurationMs: {DurationMs}.",
                    (int)response.StatusCode,
                    stopwatch.ElapsedMilliseconds);

                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException(
                        $"No fue posible autenticar con SAP. Estado {(int)response.StatusCode}.");

                _hasSession = true;
            }
            catch (HttpRequestException exception)
            {
                throw new HttpRequestException(
                    "No fue posible establecer conexion HTTPS con SAP Service Layer. " +
                    "Verifique URL, puerto, TLS y certificado del servidor.",
                    exception);
            }
            finally
            {
                _loginLock.Release();
            }
        }

        public void InvalidateSession() => _hasSession = false;
    }
}
