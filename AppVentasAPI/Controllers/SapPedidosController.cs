using AppVentasAPI.Integrations.SAP.Orders;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/sap/pedidos")]
    public sealed class SapPedidosController : ControllerBase
    {
        private readonly ISapOrderService _sapOrderService;

        public SapPedidosController(ISapOrderService sapOrderService)
        {
            _sapOrderService = sapOrderService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(SapOrderResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
        public async Task<ActionResult<SapOrderResponse>> CreateAsync(
            [FromBody] SapOrderRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                SapOrderResponse response = await _sapOrderService.CreateAsync(
                    request,
                    HttpContext.TraceIdentifier,
                    cancellationToken);
                return Created(string.Empty, response);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { mensaje = exception.Message });
            }
            catch (SapOrderCreationException exception)
            {
                return StatusCode((int)exception.ResponseStatusCode, new SapOrderResponse
                {
                    Exitoso = false,
                    Mensaje = exception.Message,
                    CodigoSap = exception.SapCode,
                    Detalle = exception.Detail,
                    CodigoCorrelacion = exception.CorrelationId,
                });
            }
            catch (HttpRequestException exception)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new SapOrderResponse
                {
                    Exitoso = false,
                    Mensaje = "No fue posible establecer conexion con SAP.",
                    Detalle = exception.Message,
                    CodigoCorrelacion = HttpContext.TraceIdentifier,
                });
            }
        }
    }
}
