using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/preciosclientes")]
    public sealed class PreciosClientesController : ControllerBase
    {
        private readonly ISapMasterDataService _sapMasterDataService;
        private readonly ILogger<PreciosClientesController> _logger;

        public PreciosClientesController(
            ISapMasterDataService sapMasterDataService,
            ILogger<PreciosClientesController> logger)
        {
            _sapMasterDataService = sapMasterDataService;
            _logger = logger;
        }

        [HttpGet("vendedor/{slpCode:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
        public async Task<IActionResult> ObtenerCatalogoVendedorAsync(
            int slpCode,
            CancellationToken cancellationToken)
        {
            if (slpCode < 0)
            {
                return BadRequest(new
                {
                    mensaje = "El SlpCode debe ser mayor o igual a cero."
                });
            }

            try
            {
                return Ok(await _sapMasterDataService.ObtenerCatalogoVendedorSAPAsync(
                    slpCode,
                    cancellationToken));
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(
                    "La consulta del catalogo SAP para SlpCode {SlpCode} excedio el tiempo limite.",
                    slpCode);
                return StatusCode(StatusCodes.Status504GatewayTimeout, new
                {
                    mensaje = "SAP no respondio dentro del tiempo permitido."
                });
            }
            catch (HttpRequestException exception)
            {
                _logger.LogError(
                    exception,
                    "No fue posible consultar el catalogo SAP para SlpCode {SlpCode}.",
                    slpCode);
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    mensaje = "No fue posible obtener el catalogo desde SAP."
                });
            }
            catch (InvalidDataException exception)
            {
                _logger.LogError(
                    exception,
                    "SAP devolvio un catalogo invalido para SlpCode {SlpCode}.",
                    slpCode);
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    mensaje = "SAP devolvio una respuesta de catalogo invalida."
                });
            }
        }
    }
}
