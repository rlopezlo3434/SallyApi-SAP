using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class SincronizacionSAPController : ControllerBase
    {
        private readonly ISapMasterDataService _sapMasterDataService;
        private readonly ILogger<SincronizacionSAPController> _logger;

        public SincronizacionSAPController(
            ISapMasterDataService sapMasterDataService,
            ILogger<SincronizacionSAPController> logger)
        {
            _sapMasterDataService = sapMasterDataService;
            _logger = logger;
        }

        [HttpGet("clientes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
        public async Task<IActionResult> ObtenerClientesSAPAsync(
            [FromQuery] int? slpCode,
            CancellationToken cancellationToken)
        {
            if (slpCode is null || slpCode < 0)
            {
                return BadRequest(new { mensaje = "El SlpCode es obligatorio y debe ser mayor o igual a cero." });
            }

            return await EjecutarConsultaSAPAsync(
                () => _sapMasterDataService.ObtenerClientesSAPAsync(slpCode.Value, cancellationToken),
                cancellationToken);
        }

        [HttpGet("vendedores")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
        public Task<IActionResult> ObtenerVendedoresSAPAsync(
            CancellationToken cancellationToken)
        {
            return EjecutarConsultaSAPAsync(
                () => _sapMasterDataService.ObtenerVendedoresSAPAsync(cancellationToken),
                cancellationToken);
        }

        [HttpGet("listas-precio")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
        public Task<IActionResult> ObtenerListasPrecioSAPAsync(
            CancellationToken cancellationToken)
        {
            return EjecutarConsultaSAPAsync(
                () => _sapMasterDataService.ObtenerListasPrecioSAPAsync(cancellationToken),
                cancellationToken);
        }

        private async Task<IActionResult> EjecutarConsultaSAPAsync<T>(
            Func<Task<IReadOnlyList<T>>> operation,
            CancellationToken requestCancellationToken)
        {
            try
            {
                return Ok(await operation());
            }
            catch (OperationCanceledException) when (!requestCancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("La consulta al catálogo maestro SAP excedió el tiempo límite.");
                return StatusCode(
                    StatusCodes.Status504GatewayTimeout,
                    new { mensaje = "SAP no respondió dentro del tiempo permitido." });
            }
            catch (HttpRequestException exception)
            {
                _logger.LogError(exception, "No fue posible consultar el catálogo maestro SAP.");
                return StatusCode(
                    StatusCodes.Status502BadGateway,
                    new { mensaje = "No fue posible obtener la información desde SAP." });
            }
            catch (InvalidDataException exception)
            {
                _logger.LogError(exception, "SAP devolvió una respuesta de catálogo inválida.");
                return StatusCode(
                    StatusCodes.Status502BadGateway,
                    new { mensaje = "SAP devolvió una respuesta inválida." });
            }
        }
    }
}
