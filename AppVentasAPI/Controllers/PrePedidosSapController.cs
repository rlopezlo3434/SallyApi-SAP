using AppVentasAPI.DTOs.Pedido.Request;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/prepedidos-sap")]
    public sealed class PrePedidosSapController : ControllerBase
    {
        private readonly IPrePedidoSapService _service;

        public PrePedidosSapController(IPrePedidoSapService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Save(
            [FromBody] GuardarPrePedidoSapRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _service.SaveAsync(request, cancellationToken));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { mensaje = exception.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> List(
            [FromQuery] int codigoVendedor,
            [FromQuery] DateTime desde,
            [FromQuery] DateTime hasta,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _service.ListAsync(
                    codigoVendedor,
                    desde,
                    hasta,
                    cancellationToken));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { mensaje = exception.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Detail(
            Guid id,
            [FromQuery] int codigoVendedor,
            CancellationToken cancellationToken)
        {
            if (codigoVendedor <= 0)
                return BadRequest(new { mensaje = "CodigoVendedor debe ser mayor que cero." });

            object? detail = await _service.GetDetailAsync(
                id,
                codigoVendedor,
                cancellationToken);
            return detail is null ? NotFound(new { mensaje = "Prepedido no encontrado." }) : Ok(detail);
        }

        [HttpPost("{id:guid}/enviar")]
        public async Task<IActionResult> Send(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _service.SendAsync(
                    id,
                    HttpContext.TraceIdentifier,
                    cancellationToken));
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new { mensaje = exception.Message });
            }
            catch (Integrations.SAP.Orders.SapOrderIndeterminateException exception)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    mensaje = "SAP recibio la solicitud, pero no fue posible confirmar el resultado. " +
                              "El prepedido quedo bloqueado para evitar un pedido duplicado.",
                    detalle = exception.Detail,
                    codigoCorrelacion = exception.CorrelationId,
                });
            }
            catch (Integrations.SAP.Orders.SapOrderCreationException exception)
            {
                return StatusCode((int)exception.ResponseStatusCode, new
                {
                    mensaje = "No se pudo crear el pedido en SAP. El prepedido continua disponible.",
                    detalle = exception.Detail,
                    codigoSap = exception.SapCode,
                    codigoCorrelacion = exception.CorrelationId,
                });
            }
            catch (HttpRequestException exception)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    mensaje = "No se pudo crear el pedido en SAP. El prepedido continua disponible.",
                    detalle = exception.Message,
                });
            }
        }

        [HttpPost("{id:guid}/pdf")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SendPdf(
            Guid id,
            [FromForm] PrePedidoRegistroOSISFormRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.PedidoJson))
                    return BadRequest(new { mensaje = "El pedido no puede estar vacio." });
                if (request.Pdf is null || request.Pdf.Length == 0)
                    return BadRequest(new { mensaje = "Debe adjuntar un PDF valido." });

                PrePedidoRegistroOSIS? order =
                    JsonConvert.DeserializeObject<PrePedidoRegistroOSIS>(request.PedidoJson);
                if (order is null)
                    return BadRequest(new { mensaje = "El pedido no tiene formato valido." });

                await using var stream = new MemoryStream();
                await request.Pdf.CopyToAsync(stream, cancellationToken);
                byte[] pdf = stream.ToArray();
                if (!HasPdfSignature(pdf))
                    return BadRequest(new { mensaje = "El archivo recibido no parece ser un PDF valido." });

                await _service.SendPdfAsync(id, order, pdf, cancellationToken);
                return Ok(new
                {
                    mensaje = "Prepedido conservado sin envío de correo.",
                    prePedidoId = id,
                });
            }
            catch (InvalidOperationException exception)
            {
                return NotFound(new { mensaje = exception.Message });
            }
            catch (JsonException exception)
            {
                return BadRequest(new { mensaje = "El pedido no tiene formato valido.", detalle = exception.Message });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "El prepedido fue creado, pero no se pudo enviar su PDF.",
                    detalle = exception.Message,
                });
            }
        }

        private static bool HasPdfSignature(byte[] content) =>
            content.Length >= 4
            && content[0] == (byte)'%'
            && content[1] == (byte)'P'
            && content[2] == (byte)'D'
            && content[3] == (byte)'F';
    }
}
