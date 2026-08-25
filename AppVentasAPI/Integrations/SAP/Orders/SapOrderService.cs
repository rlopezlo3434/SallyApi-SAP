using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AppVentasAPI.Data.Context;
using AppVentasAPI.Entities;
using AppVentasAPI.Integrations.SAP.ServiceLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AppVentasAPI.Integrations.SAP.Orders
{
    public class SapOrderCreationException : HttpRequestException
    {
        public SapOrderCreationException(
            HttpStatusCode statusCode,
            string message,
            string? sapCode,
            string? detail,
            string correlationId)
            : base(message)
        {
            ResponseStatusCode = statusCode;
            SapCode = sapCode;
            Detail = detail;
            CorrelationId = correlationId;
        }

        public HttpStatusCode ResponseStatusCode { get; }
        public string? SapCode { get; }
        public string? Detail { get; }
        public string CorrelationId { get; }
    }

    public sealed class SapOrderIndeterminateException : SapOrderCreationException
    {
        public SapOrderIndeterminateException(string message, string correlationId)
            : base(
                HttpStatusCode.BadGateway,
                "No fue posible determinar si SAP creo el pedido.",
                null,
                message,
                correlationId) { }
    }

    public interface ISapOrderService
    {
        Task<SapOrderResponse> CreateAsync(
            SapOrderRequest request,
            string codigoCorrelacion,
            CancellationToken cancellationToken);
    }

    public sealed class SapOrderService : ISapOrderService
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _httpClient;
        private readonly ISapSessionManager _sessionManager;
        private readonly ISapConnectionFactory _connectionFactory;
        private readonly AppVentasSapDbContext _dbContext;
        private readonly SapOrderSettings _settings;
        private readonly ILogger<SapOrderService> _logger;

        public SapOrderService(
            HttpClient httpClient,
            ISapSessionManager sessionManager,
            ISapConnectionFactory connectionFactory,
            AppVentasSapDbContext dbContext,
            IOptions<SapOrderSettings> options,
            ILogger<SapOrderService> logger)
        {
            _httpClient = httpClient;
            _sessionManager = sessionManager;
            _connectionFactory = connectionFactory;
            _dbContext = dbContext;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<SapOrderResponse> CreateAsync(
            SapOrderRequest request,
            string codigoCorrelacion,
            CancellationToken cancellationToken)
        {
            ValidateRequest(request);
            string correlationId = string.IsNullOrWhiteSpace(codigoCorrelacion)
                ? Guid.NewGuid().ToString("N")
                : codigoCorrelacion.Trim();
            JsonObject payload = BuildSapPayload(request);

            await _sessionManager.EnsureSessionAsync(cancellationToken);
            SapOrderAttemptResult result = await SendAsync(
                payload,
                correlationId,
                cancellationToken);

            if (result.AuthenticationFailure)
            {
                _logger.LogWarning(
                    "SAP rechazo la sesion. Se renovara y se reintentara una sola vez. CorrelationId: {CorrelationId}.",
                    correlationId);
                _sessionManager.InvalidateSession();
                await _sessionManager.EnsureSessionAsync(cancellationToken);
                result = await SendAsync(payload, correlationId, cancellationToken);
            }

            if (!result.Success)
            {
                string detail = result.Detail ?? "SAP rechazo la creacion del pedido.";
                if (result.FailureKind == SapOrderFailureKind.Indeterminate)
                    throw new SapOrderIndeterminateException(detail, correlationId);

                HttpStatusCode statusCode = result.FailureKind switch
                {
                    SapOrderFailureKind.Validation => HttpStatusCode.UnprocessableEntity,
                    SapOrderFailureKind.Timeout => HttpStatusCode.GatewayTimeout,
                    _ => HttpStatusCode.BadGateway,
                };
                throw new SapOrderCreationException(
                    statusCode,
                    "SAP rechazo la creacion del pedido.",
                    result.SapCode,
                    detail,
                    correlationId);
            }

            if (!result.DocEntry.HasValue || !result.DocNum.HasValue)
                throw new SapOrderIndeterminateException(
                    "SAP confirmo la creacion, pero no retorno DocEntry y DocNum para registrar la trazabilidad.",
                    correlationId);

            await RegisterSuccessfulOrderAsync(
                result.DocEntry.Value,
                result.DocNum.Value,
                correlationId,
                cancellationToken);

            return new SapOrderResponse
            {
                Exitoso = true,
                Mensaje = "Pedido creado correctamente en SAP.",
                DocEntry = result.DocEntry,
                DocNum = result.DocNum,
                CodigoCorrelacion = correlationId,
            };
        }

        private async Task RegisterSuccessfulOrderAsync(
            int docEntry,
            int docNum,
            string correlationId,
            CancellationToken cancellationToken)
        {
            var pedidoSap = new PedidoSap
            {
                Id = Guid.NewGuid(),
                DocEntry = docEntry,
                DocNum = docNum,
                CodigoCorrelacion = correlationId,
                FechaCreacion = DateTime.UtcNow.AddHours(-5),
            };

            try
            {
                _dbContext.PedidosSap.Add(pedidoSap);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation(
                    "Pedido SAP registrado en dbo.PedidosSap. DocEntry: {DocEntry}. DocNum: {DocNum}. CorrelationId: {CorrelationId}.",
                    docEntry,
                    docNum,
                    correlationId);
            }
            catch (Exception exception) when (exception is DbUpdateException or OperationCanceledException)
            {
                _logger.LogError(
                    exception,
                    "SAP creo el pedido, pero no se pudo registrar en dbo.PedidosSap. DocEntry: {DocEntry}. DocNum: {DocNum}. CorrelationId: {CorrelationId}.",
                    docEntry,
                    docNum,
                    correlationId);
                throw new SapOrderIndeterminateException(
                    "SAP creo el pedido, pero no se pudo guardar su trazabilidad local. No reintente automaticamente para evitar duplicados.",
                    correlationId);
            }
        }

        private async Task<SapOrderAttemptResult> SendAsync(
            JsonObject payload,
            string correlationId,
            CancellationToken cancellationToken)
        {
            Uri endpoint = _connectionFactory.CreateEndpoint(_settings.Endpoints.Orders);
            var stopwatch = Stopwatch.StartNew();

            try
            {
                using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
                    endpoint,
                    payload,
                    JsonOptions,
                    cancellationToken);
                stopwatch.Stop();
                string body = await response.Content.ReadAsStringAsync(cancellationToken);

                _logger.LogInformation(
                    "POST SAP Orders finalizado. CorrelationId: {CorrelationId}. StatusCode: {StatusCode}. DurationMs: {DurationMs}.",
                    correlationId,
                    (int)response.StatusCode,
                    stopwatch.ElapsedMilliseconds);

                if (response.IsSuccessStatusCode)
                {
                    (int DocEntry, int DocNum)? success = ParseSuccess(body);
                    return success.HasValue
                        ? SapOrderAttemptResult.Created(success.Value.DocEntry, success.Value.DocNum)
                        : SapOrderAttemptResult.Failed(
                            "SAP confirmo la creacion, pero no retorno DocEntry y DocNum.");
                }

                (string? Code, string Message) error = ParseSapError(body);
                bool authenticationFailure = response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden
                    || string.Equals(error.Code, "301", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(error.Code, "-1001", StringComparison.OrdinalIgnoreCase);

                SapOrderFailureKind failureKind = authenticationFailure
                    ? SapOrderFailureKind.Authentication
                    : response.StatusCode is HttpStatusCode.BadRequest
                        or HttpStatusCode.UnprocessableEntity
                        or HttpStatusCode.Conflict
                            ? SapOrderFailureKind.Validation
                            : SapOrderFailureKind.DependencyUnavailable;
                return SapOrderAttemptResult.Failed(
                    error.Message,
                    authenticationFailure,
                    failureKind,
                    error.Code);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return SapOrderAttemptResult.Failed(
                    "Timeout durante el envio del pedido a SAP; no fue posible confirmar el resultado.",
                    failureKind: SapOrderFailureKind.Indeterminate);
            }
            catch (HttpRequestException exception)
            {
                _logger.LogError(
                    exception,
                    "Fallo de conectividad con SAP Orders. CorrelationId: {CorrelationId}.",
                    correlationId);
                return SapOrderAttemptResult.Failed(
                    "Fallo de conectividad durante el envio del pedido a SAP; no fue posible confirmar el resultado.",
                    failureKind: SapOrderFailureKind.Indeterminate);
            }
        }

        private void ValidateRequest(SapOrderRequest request)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(request.CodigoCliente))
                errors.Add("CodigoCliente es obligatorio.");
            if (request.CodigoVendedor < 0)
                errors.Add("CodigoVendedor no puede ser negativo.");
            if (request.CodigoCondicionPago < 0)
                errors.Add("CodigoCondicionPago no puede ser negativo.");
            if (string.IsNullOrWhiteSpace(request.Moneda))
                errors.Add("Moneda es obligatoria.");
            if (request.Productos is null || request.Productos.Count == 0)
                errors.Add("Debe enviar al menos un producto.");
            if (_settings.MaxOrderLines > 0
                && request.Productos is not null
                && request.Productos.Count > _settings.MaxOrderLines)
                errors.Add($"El pedido excede el maximo configurado de {_settings.MaxOrderLines} productos.");

            if (request.Productos is not null)
            {
                for (int index = 0; index < request.Productos.Count; index++)
                {
                    SapOrderProductRequest product = request.Productos[index];
                    if (string.IsNullOrWhiteSpace(product.CodigoProducto))
                        errors.Add($"Producto {index + 1}: CodigoProducto es obligatorio.");
                    if (product.Cantidad <= 0)
                        errors.Add($"Producto {index + 1}: Cantidad debe ser mayor que cero.");
                }
            }

            if (errors.Count > 0) throw new ArgumentException(string.Join(" ", errors));
        }

        private JsonObject BuildSapPayload(SapOrderRequest request)
        {
            var payload = new JsonObject
            {
                ["CardCode"] = request.CodigoCliente.Trim(),
                ["DocDate"] = FormatDate(request.FechaDocumento),
                ["DocDueDate"] = FormatDate(request.FechaVencimiento),
                ["TaxDate"] = FormatDate(request.FechaFactura),
                ["U_SYP_TVENTA"] = string.IsNullOrWhiteSpace(_settings.TipoVenta)
                    ? "01"
                    : _settings.TipoVenta.Trim(),
                ["SalesPersonCode"] = request.CodigoVendedor,
                ["PaymentGroupCode"] = request.CodigoCondicionPago,
                ["DocCurrency"] = request.Moneda.Trim(),
            };

            var lines = new JsonArray();
            foreach (SapOrderProductRequest product in request.Productos)
            {
                lines.Add(new JsonObject
                {
                    ["ItemCode"] = product.CodigoProducto.Trim(),
                    ["Quantity"] = product.Cantidad,
                });
            }
            payload["DocumentLines"] = lines;
            return payload;
        }

        private static (int DocEntry, int DocNum)? ParseSuccess(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;

            try
            {
                using JsonDocument document = JsonDocument.Parse(body);
                JsonElement root = document.RootElement;
                if (!root.TryGetProperty("DocEntry", out JsonElement docEntry)
                    || !docEntry.TryGetInt32(out int docEntryValue)
                    || !root.TryGetProperty("DocNum", out JsonElement docNum)
                    || !docNum.TryGetInt32(out int docNumValue))
                    return null;

                return (docEntryValue, docNumValue);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static (string? Code, string Message) ParseSapError(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return (null, "SAP no retorno detalle del error.");

            try
            {
                using JsonDocument document = JsonDocument.Parse(body);
                if (!document.RootElement.TryGetProperty("error", out JsonElement error))
                    return (null, "SAP retorno un error no estandar.");

                string? code = error.TryGetProperty("code", out JsonElement codeElement)
                    ? codeElement.ValueKind == JsonValueKind.String
                        ? codeElement.GetString()
                        : codeElement.GetRawText()
                    : null;
                string? message = null;
                if (error.TryGetProperty("message", out JsonElement messageElement))
                {
                    message = messageElement.ValueKind == JsonValueKind.Object
                        && messageElement.TryGetProperty("value", out JsonElement valueElement)
                            ? valueElement.GetString()
                            : messageElement.ValueKind == JsonValueKind.String
                                ? messageElement.GetString()
                                : null;
                }
                return (code, message ?? "SAP rechazo la solicitud.");
            }
            catch (JsonException)
            {
                return (null, "SAP retorno un error no legible.");
            }
        }

        private static string FormatDate(DateTime value) =>
            value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        private sealed record SapOrderAttemptResult(
            bool Success,
            bool AuthenticationFailure,
            SapOrderFailureKind FailureKind,
            int? DocEntry,
            int? DocNum,
            string? SapCode,
            string? Detail)
        {
            public static SapOrderAttemptResult Created(int docEntry, int docNum) =>
                new(true, false, SapOrderFailureKind.None, docEntry, docNum, null, null);

            public static SapOrderAttemptResult Failed(
                string detail,
                bool authenticationFailure = false,
                SapOrderFailureKind failureKind = SapOrderFailureKind.DependencyUnavailable,
                string? sapCode = null) =>
                new(false, authenticationFailure, failureKind, null, null, sapCode, detail);
        }

        private enum SapOrderFailureKind
        {
            None,
            Validation,
            Authentication,
            DependencyUnavailable,
            Timeout,
            Indeterminate,
        }
    }
}
