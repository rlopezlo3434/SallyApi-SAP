using AppVentasAPI.Data.Context;
using AppVentasAPI.DTOs.Pedido.Request;
using AppVentasAPI.DTOs.Pedido.Response;
using AppVentasAPI.Entities;
using AppVentasAPI.Integrations.SAP.Orders;
using AppVentasAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;

namespace AppVentasAPI.Services
{
    public sealed class PrePedidoSapService : IPrePedidoSapService
    {
        private readonly AppVentasSapDbContext _context;
        private readonly ISapOrderService _sapOrders;
        private readonly ILogger<PrePedidoSapService> _logger;

        public PrePedidoSapService(
            AppVentasSapDbContext context,
            ISapOrderService sapOrders,
            ILogger<PrePedidoSapService> logger)
        {
            _context = context;
            _sapOrders = sapOrders;
            _logger = logger;
        }

        public async Task<CrearPrePedidoSapResponseDto> SaveAsync(
            GuardarPrePedidoSapRequest request,
            CancellationToken cancellationToken)
        {
            ValidateSave(request);
            DateTime now = DateTime.UtcNow.AddHours(-5);
            Guid preOrderId = request.Id ?? Guid.NewGuid();
            PrePedidoSap? existing = await _context.PrePedidosSap
                .Include(item => item.Detalles)
                .Where(item => item.Id == preOrderId)
                .SingleOrDefaultAsync(cancellationToken);
            if (existing is not null)
            {
                if (!string.Equals(existing.CodigoCliente, request.CodigoCliente.Trim(), StringComparison.Ordinal)
                    || existing.CodigoVendedor != request.CodigoVendedor
                    || !DetailsMatch(existing.Detalles, request.Productos))
                {
                    throw new ArgumentException(
                        "El GUID ya pertenece a un prepedido con contenido diferente.");
                }

                if (string.IsNullOrWhiteSpace(existing.CodigoPrePedido))
                {
                    existing.CodigoPrePedido = await GeneratePreOrderCodeAsync(now, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                _logger.LogInformation(
                    "[SYNC][PREPEDIDO] Reintento idempotente para {PrePedidoId}; no se insertara un duplicado.",
                    preOrderId);
                return CreateResponse(existing);
            }

            string preOrderCode = await GeneratePreOrderCodeAsync(now, cancellationToken);

            var preOrder = new PrePedidoSap
            {
                Id = preOrderId,
                CodigoPrePedido = preOrderCode,
                CodigoCliente = request.CodigoCliente.Trim(),
                NombreCliente = request.NombreCliente?.Trim(),
                CodigoVendedor = request.CodigoVendedor,
                CodigoCondicionPago = request.CodigoCondicionPago,
                FechaDocumento = now.Date,
                FechaVencimiento = now.Date.AddDays(7),
                FechaFactura = now.Date,
                Moneda = string.IsNullOrWhiteSpace(request.Moneda) ? "S/" : request.Moneda.Trim(),
                Observacion = request.Observacion?.Trim(),
                Estado = "BORRADOR",
                FechaCreacion = now,
                Detalles = request.Productos.Select(item => new PrePedidoSapDetalle
                {
                    Id = item.Id ?? Guid.NewGuid(),
                    PrePedidoSapId = preOrderId,
                    CodigoProducto = item.CodigoProducto.Trim(),
                    CodigoGenerico = item.CodigoGenerico?.Trim(),
                    DescripcionProducto = item.DescripcionProducto?.Trim(),
                    Cantidad = item.Cantidad,
                    Precio = item.Precio,
                    Moneda = item.Moneda?.Trim() ?? request.Moneda?.Trim(),
                    ListNum = item.ListNum,
                    ObservacionProducto = item.ObservacionProducto?.Trim(),
                }).ToList(),
            };

            _context.PrePedidosSap.Add(preOrder);
            try
            {
                // EF Core ejecuta este SaveChanges como una transaccion: cabecera y detalles
                // se confirman juntos o se revierten juntos.
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                _context.ChangeTracker.Clear();
                PrePedidoSap? concurrent = await _context.PrePedidosSap.AsNoTracking()
                    .Include(item => item.Detalles)
                    .SingleOrDefaultAsync(item => item.Id == preOrderId, cancellationToken);
                if (concurrent is not null
                    && string.Equals(
                        concurrent.CodigoCliente,
                        request.CodigoCliente.Trim(),
                        StringComparison.Ordinal)
                    && concurrent.CodigoVendedor == request.CodigoVendedor
                    && DetailsMatch(concurrent.Detalles, request.Productos))
                {
                    _logger.LogInformation(
                        "[SYNC][PREPEDIDO] Insercion concurrente ya confirmada para {PrePedidoId}.",
                        preOrderId);
                    return CreateResponse(concurrent);
                }
                throw;
            }

            _logger.LogInformation(
                "[PREORDER] PrePedido creado. PrePedidoId={PrePedidoId}, CodigoPrePedido={CodigoPrePedido}, DetailCount={DetailCount}",
                preOrder.Id,
                preOrder.CodigoPrePedido,
                preOrder.Detalles.Count);
            return CreateResponse(preOrder);
        }

        private async Task<string> GeneratePreOrderCodeAsync(
            DateTime creationDate,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("[PREORDER] Generando correlativo...");
            var connection = _context.Database.GetDbConnection();
            bool closeConnection = connection.State != ConnectionState.Open;
            if (closeConnection) await connection.OpenAsync(cancellationToken);

            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT NEXT VALUE FOR dbo.SeqPrePedidoSap;";
                object? value = await command.ExecuteScalarAsync(cancellationToken);
                long sequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                if (sequence is < 1 or > 999999)
                    throw new InvalidOperationException(
                        "La secuencia de PrePedidos excedio el rango de seis digitos.");

                string code = creationDate.ToString("ddMMyyyy", CultureInfo.InvariantCulture)
                    + sequence.ToString("D6", CultureInfo.InvariantCulture);
                _logger.LogInformation(
                    "[PREORDER] Sequence obtenido: {Sequence}; CodigoPrePedido: {CodigoPrePedido}",
                    sequence,
                    code);
                return code;
            }
            finally
            {
                if (closeConnection) await connection.CloseAsync();
            }
        }

        private static CrearPrePedidoSapResponseDto CreateResponse(PrePedidoSap preOrder) => new()
        {
            PrePedidoId = preOrder.Id,
            CodigoPrePedido = preOrder.CodigoPrePedido
                ?? throw new InvalidOperationException("El PrePedido no tiene codigo visible."),
            Estado = preOrder.Estado,
        };

        private static bool DetailsMatch(
            ICollection<PrePedidoSapDetalle> stored,
            IReadOnlyCollection<GuardarPrePedidoSapDetalleRequest> requested)
        {
            if (stored.Count != requested.Count) return false;
            return requested.All(candidate => candidate.Id.HasValue && stored.Any(item =>
                item.Id == candidate.Id.Value
                && item.CodigoProducto == candidate.CodigoProducto.Trim()
                && item.Cantidad == candidate.Cantidad
                && item.Precio == candidate.Precio));
        }

        public async Task<IReadOnlyList<PrePedidoSapResumenDto>> ListAsync(
            int codigoVendedor,
            DateTime desde,
            DateTime hasta,
            CancellationToken cancellationToken)
        {
            ValidateList(codigoVendedor, desde, hasta);
            DateTime fechaDesde = desde.Date;
            DateTime fechaHasta = hasta.Date;

            return await _context.PrePedidosSap.AsNoTracking()
                .Where(item =>
                    item.CodigoVendedor == codigoVendedor
                    && item.FechaDocumento >= fechaDesde
                    && item.FechaDocumento <= fechaHasta)
                .OrderByDescending(item => item.FechaDocumento)
                .ThenByDescending(item => item.FechaCreacion)
                .Select(item => new PrePedidoSapResumenDto
                {
                    Id = item.Id,
                    CodigoPrePedido = item.CodigoPrePedido,
                    CodigoCliente = item.CodigoCliente,
                    NombreCliente = item.NombreCliente,
                    CodigoVendedor = item.CodigoVendedor,
                    FechaDocumento = item.FechaDocumento,
                    FechaCreacion = item.FechaCreacion,
                    Estado = item.Estado,
                    NumeroPedidoSap = item.NumeroPedidoSap,
                    CantidadProductos = item.Detalles.Count,
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<PrePedidoSapDto?> GetDetailAsync(
            Guid id,
            int codigoVendedor,
            CancellationToken cancellationToken)
        {
            if (id == Guid.Empty) throw new ArgumentException("El identificador del prepedido no es valido.");
            if (codigoVendedor <= 0) throw new ArgumentException("CodigoVendedor debe ser mayor que cero.");

            return await _context.PrePedidosSap.AsNoTracking()
                .Where(item => item.Id == id && item.CodigoVendedor == codigoVendedor)
                .Select(item => new PrePedidoSapDto
                {
                    Id = item.Id,
                    CodigoPrePedido = item.CodigoPrePedido,
                    CodigoCliente = item.CodigoCliente,
                    NombreCliente = item.NombreCliente,
                    CodigoVendedor = item.CodigoVendedor,
                    CodigoCondicionPago = item.CodigoCondicionPago,
                    FechaDocumento = item.FechaDocumento,
                    FechaVencimiento = item.FechaVencimiento,
                    FechaFactura = item.FechaFactura,
                    Moneda = item.Moneda,
                    Observacion = item.Observacion,
                    Estado = item.Estado,
                    NumeroPedidoSap = item.NumeroPedidoSap,
                    DocEntrySap = item.DocEntrySap,
                    CodigoCorrelacionSap = item.CodigoCorrelacionSap,
                    Detalles = item.Detalles.Select(detail => new PrePedidoSapDetalleDto
                    {
                        Id = detail.Id,
                        PrePedidoSapId = detail.PrePedidoSapId,
                        CodigoProducto = detail.CodigoProducto,
                        CodigoGenerico = detail.CodigoGenerico,
                        DescripcionProducto = detail.DescripcionProducto,
                        Cantidad = detail.Cantidad,
                        Precio = detail.Precio,
                        Moneda = detail.Moneda,
                        ListNum = detail.ListNum,
                        ObservacionProducto = detail.ObservacionProducto,
                    }).ToList(),
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static void ValidateList(int codigoVendedor, DateTime desde, DateTime hasta)
        {
            if (codigoVendedor <= 0)
                throw new ArgumentException("CodigoVendedor debe ser mayor que cero.");
            if (desde == default || hasta == default)
                throw new ArgumentException("Desde y Hasta son obligatorios.");
            if (desde.Date > hasta.Date)
                throw new ArgumentException("La fecha Desde no puede ser posterior a Hasta.");
        }

        public async Task<SapOrderResponse> SendAsync(
            Guid id,
            string codigoCorrelacion,
            CancellationToken cancellationToken)
        {
            int locked = await _context.Database.ExecuteSqlInterpolatedAsync($@"
UPDATE dbo.PrePedidoSap
SET Estado = 'ENVIANDO', FechaActualizacion = SYSDATETIME()
WHERE Id = {id} AND Estado = 'BORRADOR' AND NumeroPedidoSap IS NULL;", cancellationToken);
            if (locked != 1)
            {
                throw new InvalidOperationException(
                    "El prepedido no existe, ya fue trabajado o esta siendo enviado.");
            }

            PrePedidoSap preOrder = await _context.PrePedidosSap.AsNoTracking()
                .Include(item => item.Detalles)
                .SingleAsync(item => item.Id == id, cancellationToken);
            SapOrderResponse response;
            try
            {
                SapOrderRequest request = BuildSapRequest(preOrder);
                response = await _sapOrders.CreateAsync(
                    request,
                    codigoCorrelacion,
                    cancellationToken);
                if (!response.Exitoso || !response.DocNum.HasValue)
                {
                    throw new HttpRequestException(
                        response.Detalle ?? response.Mensaje ?? "SAP no confirmo la creacion del pedido.");
                }
            }
            catch (SapOrderIndeterminateException)
            {
                _logger.LogError(
                    "[PEDIDO][SAP] Resultado indeterminado para PrePedidoId={PrePedidoId}. " +
                    "Se conserva ENVIANDO para impedir un pedido duplicado.",
                    id);
                throw;
            }
            catch
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($@"
UPDATE dbo.PrePedidoSap
SET Estado = 'BORRADOR', FechaActualizacion = SYSDATETIME()
WHERE Id = {id} AND Estado = 'ENVIANDO' AND NumeroPedidoSap IS NULL;", CancellationToken.None);
                throw;
            }

            // SAP ya confirmo la creacion. Si falla esta escritura se conserva ENVIANDO
            // para impedir que un reintento cree el mismo pedido dos veces.
            int updated = await _context.Database.ExecuteSqlInterpolatedAsync($@"
UPDATE dbo.PrePedidoSap
SET Estado = 'TRABAJADO', NumeroPedidoSap = {response.DocNum},
    DocEntrySap = {response.DocEntry}, CodigoCorrelacionSap = {response.CodigoCorrelacion},
    FechaActualizacion = SYSDATETIME()
WHERE Id = {id} AND Estado = 'ENVIANDO' AND NumeroPedidoSap IS NULL;", cancellationToken);
            if (updated != 1) throw new InvalidOperationException("No se pudo confirmar el prepedido trabajado.");
            return response;
        }

        public async Task SendPdfAsync(
            Guid id,
            PrePedidoRegistroOSIS request,
            byte[] pdfBytes,
            CancellationToken cancellationToken)
        {
            if (id == Guid.Empty) throw new ArgumentException("El identificador del prepedido no es valido.");
            if (pdfBytes.Length == 0) throw new ArgumentException("El PDF esta vacio.");

            PrePedidoSap? preOrder = await _context.PrePedidosSap.AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (preOrder is null) throw new InvalidOperationException($"No existe el prepedido {id}.");
            if (string.IsNullOrWhiteSpace(preOrder.CodigoPrePedido))
                throw new InvalidOperationException("El prepedido no tiene CodigoPrePedido asignado.");

            _logger.LogInformation(
                "[PREPEDIDO][PDF] Solicitud omitida: los PrePedidos no envian correo. PrePedidoId={PrePedidoId}",
                id);
        }

        private static SapOrderRequest BuildSapRequest(PrePedidoSap preOrder)
        {
            if (!preOrder.CodigoCondicionPago.HasValue || preOrder.CodigoCondicionPago <= 0)
                throw new InvalidOperationException("El prepedido no tiene condicion de pago valida.");
            if (!preOrder.FechaVencimiento.HasValue || !preOrder.FechaFactura.HasValue)
                throw new InvalidOperationException("El prepedido no tiene fechas validas.");
            if (string.IsNullOrWhiteSpace(preOrder.Moneda))
                throw new InvalidOperationException("El prepedido no tiene moneda.");
            if (!preOrder.Detalles.Any())
                throw new InvalidOperationException("El prepedido no contiene productos.");

            return new SapOrderRequest
            {
                CodigoCliente = preOrder.CodigoCliente,
                CodigoVendedor = preOrder.CodigoVendedor,
                CodigoCondicionPago = preOrder.CodigoCondicionPago.Value,
                FechaDocumento = preOrder.FechaDocumento,
                FechaVencimiento = preOrder.FechaVencimiento.Value,
                FechaFactura = preOrder.FechaFactura.Value,
                Moneda = preOrder.Moneda,
                Productos = preOrder.Detalles.Select(item => new SapOrderProductRequest
                {
                    CodigoProducto = item.CodigoProducto,
                    Cantidad = item.Cantidad,
                }).ToList(),
            };
        }

        private void ValidateSave(GuardarPrePedidoSapRequest request)
        {
            var errors = new List<string>();

            AddValidationErrorIf(
                string.IsNullOrWhiteSpace(request.CodigoCliente),
                "CodigoCliente es obligatorio.", errors);
            AddValidationErrorIf(
                request.CodigoVendedor <= 0,
                "CodigoVendedor debe ser mayor que cero.", errors);
            AddValidationErrorIf(
                !request.CodigoCondicionPago.HasValue || request.CodigoCondicionPago <= 0,
                "CodigoCondicionPago debe ser mayor que cero.", errors);
            AddValidationErrorIf(
                string.IsNullOrWhiteSpace(request.Moneda),
                "Moneda es obligatoria.", errors);
            AddValidationErrorIf(
                request.Productos is null || request.Productos.Count == 0,
                "Debe incluir al menos un producto.", errors);
            AddValidationErrorIf(
                request.Id == Guid.Empty,
                "Id no puede ser un GUID vacio.", errors);

            if (request.Productos is not null)
            {
                if (request.Id.HasValue && request.Productos.Any(item =>
                    item.PrePedidoSapId.HasValue && item.PrePedidoSapId != request.Id))
                {
                    errors.Add("Todos los detalles deben pertenecer al GUID de la cabecera.");
                }
                if (request.Productos.Where(item => item.Id.HasValue)
                    .GroupBy(item => item.Id)
                    .Any(group => group.Count() > 1))
                {
                    errors.Add("Los GUID de detalle no pueden estar duplicados.");
                }
                if (request.Productos.Any(item => item.Id == Guid.Empty))
                {
                    errors.Add("El GUID de detalle no puede estar vacio.");
                }

                for (int index = 0; index < request.Productos.Count; index++)
                {
                    GuardarPrePedidoSapDetalleRequest item = request.Productos[index];
                    string position = $"Producto {index + 1}";
                    AddValidationErrorIf(
                        string.IsNullOrWhiteSpace(item.CodigoProducto),
                        $"{position}: CodigoProducto/ItemCode es obligatorio.", errors);
                    AddValidationErrorIf(
                        item.Cantidad <= 0,
                        $"{position}: Cantidad debe ser mayor que cero.", errors);
                    AddValidationErrorIf(
                        !item.Precio.HasValue || item.Precio <= 0,
                        $"{position}: Precio debe ser mayor que cero.", errors);
                }
            }

            if (errors.Count > 0)
                throw new ArgumentException(string.Join(" ", errors));
        }

        private void AddValidationErrorIf(bool condition, string message, List<string> errors)
        {
            if (!condition) return;

            errors.Add(message);
            _logger.LogWarning("[PREPEDIDO][VALIDACION] {ValidationError}", message);
        }
    }
}
