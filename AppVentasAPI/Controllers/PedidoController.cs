using AppVentasAPI.Interfaces;
using AppVentasAPI.DTOs.Pedido.Request;
using AppVentasAPI.Integrations.Email;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace AppVentasAPI.Controllers
{
    /// <summary>
    /// Expone las operaciones HTTP de pedidos. La consulta a SAP y la lógica de negocio
    /// se delegan a casos de uso y servicios para mantener el controlador liviano.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public sealed class PedidoController : ControllerBase
    {
        private readonly IPedidoService _orders;
        private readonly ISapSyncService _sapCatalog;
        private readonly EmailSettings _emailSettings;

        public PedidoController(
            IPedidoService orders,
            ISapSyncService sapCatalog,
            IOptions<EmailSettings> emailSettings)
        {
            _orders = orders;
            _sapCatalog = sapCatalog;
            _emailSettings = emailSettings.Value;
        }

        /// <summary>Sincroniza en la base local los pedidos obtenidos desde SAP.</summary>
        [HttpGet("sap/registro")]
        public async Task<IActionResult> Sync()
        {
            try
            {
                var result = await _sapCatalog.SyncOrders();
                return Ok(new
                {
                    mensaje = "Pedidos obtenidos correctamente desde SAP.",
                    cantidad = result.Count,
                    pedidos = result.Items
                });
            }
            catch (Exception exception)
            {
                return BadRequest(new
                {
                    mensaje = "Error consultando SAP.",
                    detalle = exception.Message,
                    pila = exception.StackTrace
                });
            }
        }

        /// <summary>
        /// Mantiene temporalmente el vendedor histórico hasta que esta consulta reciba
        /// la identidad real desde el aplicativo de ventas.
        /// </summary>
        [HttpGet("vendedor/total")]
        public async Task<IActionResult> TotalBySalesperson()
        {
            try { return Ok(await _orders.TotalPedidosVendedor("renzo.lopez")); }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }

        [HttpGet("vendedor")]
        public async Task<IActionResult> CustomersWithOrders([FromQuery] string nombreVendedor)
        {
            try
            {
                if (string.IsNullOrEmpty(nombreVendedor)) return BadRequest("El token no contiene el nombre de vendedor o el header es inválido.");
                return Ok(await _orders.ClientesConPedidos(nombreVendedor));
            }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }

        [HttpGet("cliente")]
        public async Task<IActionResult> ByCustomer([FromQuery] string ruc)
        {
            try { return Ok(await _orders.PedidosCliente(ruc)); }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }

        [HttpGet("prePedido")]
        public async Task<IActionResult> PreOrders([FromQuery] string codigoVendedor)
        {
            try { return Ok(await _orders.ListarPrePedido(codigoVendedor)); }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }

        [HttpGet("prePedido/detalle/{id}")]
        public async Task<IActionResult> PreOrderDetail(int id)
        {
            try
            {
                var result = await _orders.ObtenerDetallePrePedido(id);
                return result is null ? NotFound("Pre pedido no encontrado") : Ok(result);
            }
            catch (Exception exception) { return StatusCode(500, $"Error: {exception.Message}"); }
        }

        /// <summary>
        /// Genera un pedido usando el nombre de vendedor enviado dentro del cuerpo.
        /// Las credenciales SMTP se obtienen de appsettings mediante opciones tipadas.
        /// </summary>
        [HttpPost("generarPedido")]
        public async Task<IActionResult> Create([FromBody] PedidoRegistro request)
        {
            try
            {
                // Compatibilidad: el frontend actual todavía puede omitir el nuevo campo.
                string salesperson = string.IsNullOrWhiteSpace(request.NombreVendedor)
                    ? "renzo.lopez"
                    : request.NombreVendedor.Trim();

                return Ok(await _orders.GenerarPedidoAsync(
                    salesperson,
                    request,
                    _emailSettings.From.User,
                    _emailSettings.From.Password));
            }
            catch (Exception exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al generar el pedido",
                    detalle = exception.Message,
                    inner = exception.InnerException?.Message
                });
            }
        }

        [HttpPost("generarPedidoOSIS")]
        public async Task<IActionResult> CreateInOsis(
            [FromBody] PedidoRegistroOSIS request,
            [FromQuery] string codigoVendedor)
        {
            try
            {
                return Ok(await _orders.GenerarPedidoAsyncSP(request, codigoVendedor));
            }
            catch (Exception exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al generar el pedido",
                    detalle = exception.Message,
                    inner = exception.InnerException?.Message
                });
            }
        }

        [HttpPost("generarPrePedidoOSIS")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateOsisPreOrder([FromForm] PrePedidoRegistroOSISFormRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.PedidoJson))
                    return BadRequest("El pedido no puede estar vacío.");
                if (request.Pdf is null)
                    return BadRequest("No llegó ningún archivo PDF.");
                if (request.Pdf.Length == 0)
                    return BadRequest("El PDF llegó vacío.");

                PrePedidoRegistroOSIS? order = JsonConvert.DeserializeObject<PrePedidoRegistroOSIS>(request.PedidoJson);
                if (order is null) return BadRequest("El pedido no tiene formato válido.");

                await using var stream = new MemoryStream();
                await request.Pdf.CopyToAsync(stream);
                byte[] pdf = stream.ToArray();
                string header = GetPdfHeader(pdf);

                if (!HasValidPdfSignature(pdf))
                {
                    return BadRequest(new
                    {
                        mensaje = "El archivo recibido no parece ser un PDF válido.",
                        fileName = request.Pdf.FileName,
                        contentType = request.Pdf.ContentType,
                        length = request.Pdf.Length,
                        bytesLength = pdf.Length,
                        header
                    });
                }

                int id = await _orders.GuardarPrePedido(order);
                return Ok(new
                {
                    mensaje = "Prepedido guardado sin envío de correo.",
                    prePedidoId = id,
                    pdf = new
                    {
                        fileName = request.Pdf.FileName,
                        contentType = request.Pdf.ContentType,
                        length = request.Pdf.Length,
                        bytesLength = pdf.Length,
                        header
                    }
                });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al generar el pedido o enviar el correo",
                    detalle = exception.Message,
                    inner = exception.InnerException?.Message,
                    stack = exception.StackTrace
                });
            }
        }

        [HttpPost("MarcarPrePedidoComoTrabajado")]
        public async Task<IActionResult> MarkAsProcessed([FromQuery] int id)
        {
            try { return Ok(await _orders.MarcarPrePedidoComoTrabajado(id)); }
            catch (Exception exception)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar el prepedido", detalle = exception.Message, inner = exception.InnerException?.Message });
            }
        }

        [HttpPost("registrarPrePedidoOSIS")]
        public async Task<IActionResult> RegisterOsisPreOrder([FromBody] PrePedidoRegistroOSIS request)
        {
            try
            {
                int id = await _orders.GuardarPrePedido(request);
                return Ok(new
                {
                    mensaje = "Prepedido registrado correctamente.",
                    prePedidoId = id
                });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al registrar el prepedido.",
                    detalle = exception.Message,
                    inner = exception.InnerException?.Message
                });
            }
        }

        [HttpPost("prePedidoOSIS/{id:int}/pdf")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SendOsisPreOrderPdf(
            [FromRoute] int id,
            [FromForm] PrePedidoRegistroOSISFormRequest request)
        {
            try
            {
                var payload = await ReadPdfRequest(request);
                if (payload.Error is not null) return BadRequest(new { mensaje = payload.Error });

                return Ok(new
                {
                    mensaje = $"Prepedido #{id} conservado sin envío de correo.",
                    prePedidoId = id
                });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al enviar el PDF del prepedido.",
                    detalle = exception.Message,
                    inner = exception.InnerException?.Message
                });
            }
        }

        [HttpPost("pedidoOSIS/pdf")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SendOsisOrderPdf(
            [FromForm] PrePedidoRegistroOSISFormRequest request)
        {
            try
            {
                var payload = await ReadPdfRequest(request);
                if (payload.Error is not null) return BadRequest(new { mensaje = payload.Error });

                await _orders.EnviarPdfPedido(
                    payload.Order!,
                    payload.Pdf!,
                    request.NumeroPedido);
                return Ok(new { mensaje = "PDF del pedido enviado correctamente." });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al enviar el PDF del pedido.",
                    detalle = exception.Message,
                    inner = exception.InnerException?.Message
                });
            }
        }

        [HttpGet("pendientes")]
        public async Task<IActionResult> SyncPending()
        {
            try
            {
                var result = await _sapCatalog.SyncPendingOrders();
                if (result.Approved == 0 && result.Rejected == 0 && result.Generated.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay pedidos pendientes para sincronizar.",
                        cantidad = 0,
                        pedidosPendientes = Array.Empty<object>()
                    });
                }

                return Ok(new
                {
                    mensaje = "Sincronización completada.",
                    aprobados = result.Approved,
                    rechazados = result.Rejected,
                    generados = result.Generated
                });
            }
            catch (Exception exception)
            {
                return BadRequest(new
                {
                    mensaje = "Error consultando SAP.",
                    detalle = exception.Message,
                    pila = exception.StackTrace
                });
            }
        }

        [HttpPost("guardarPrePedido")]
        public async Task<IActionResult> SavePreOrder([FromBody] PrePedidoRegistroOSIS request)
        {
            try { return Ok(await _orders.GuardarPrePedido(request)); }
            catch (Exception exception) { return StatusCode(500, $"Error al guardar los Pre-Pedidos: {exception.Message}"); }
        }

        [HttpGet("listadoPedidosCliente")]
        public async Task<IActionResult> CustomerOrders(
            [FromQuery] string codVendedor,
            [FromQuery] string periodoInicio,
            [FromQuery] string periodoFin)
        {
            try { return Ok(await _orders.listadoPedidosCliente(codVendedor, periodoInicio, periodoFin)); }
            catch (Exception exception) { return StatusCode(500, $"Error al guardar los Pedidos: {exception.Message}"); }
        }

        /// <summary>
        /// Valida la firma binaria mínima de un PDF sin introducir un helper global
        /// para una regla utilizada únicamente por este endpoint.
        /// </summary>
        private static async Task<(PrePedidoRegistroOSIS? Order, byte[]? Pdf, string? Error)> ReadPdfRequest(
            PrePedidoRegistroOSISFormRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.PedidoJson))
                return (null, null, "El pedido no puede estar vacio.");
            if (request.Pdf is null || request.Pdf.Length == 0)
                return (null, null, "Debe adjuntar un PDF valido.");

            var order = JsonConvert.DeserializeObject<PrePedidoRegistroOSIS>(request.PedidoJson);
            if (order is null) return (null, null, "El pedido no tiene formato valido.");

            await using var stream = new MemoryStream();
            await request.Pdf.CopyToAsync(stream);
            byte[] pdf = stream.ToArray();
            return HasValidPdfSignature(pdf)
                ? (order, pdf, null)
                : (null, null, "El archivo recibido no parece ser un PDF valido.");
        }

        private static bool HasValidPdfSignature(byte[] content) =>
            content.Length >= 4 && GetPdfHeader(content) == "%PDF";

        private static string GetPdfHeader(byte[] content) =>
            content.Length < 4 ? string.Empty : System.Text.Encoding.ASCII.GetString(content, 0, 4);
    }
}
