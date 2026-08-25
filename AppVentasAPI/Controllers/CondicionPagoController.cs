using AppVentasAPI.Interfaces;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class CondicionPagoController : ControllerBase
    {
        private readonly ISapSyncService _sapCatalog;
        private readonly ICondicionPagoService _paymentTerms;

        public CondicionPagoController(ISapSyncService sapCatalog, ICondicionPagoService paymentTerms)
        {
            _sapCatalog = sapCatalog;
            _paymentTerms = paymentTerms;
        }

        [HttpGet("sap/registro")]
        public async Task<IActionResult> Sync()
        {
            try
            {
                var result = await _sapCatalog.SyncPaymentTerms();
                return Ok(new { mensaje = "Condiciones de Pago obtenidos correctamente desde SAP.", cantidad = result.Count, condicionPagos = result.Items });
            }
            catch (Exception exception) { return BadRequest(new { mensaje = "Error consultando SAP.", detalle = exception.Message, pila = exception.StackTrace }); }
        }

        [Authorize]
        [HttpGet("listCondicionPago")]
        public async Task<IActionResult> List()
        {
            try { return Ok(await _paymentTerms.listCondicionPago()); }
            catch (Exception exception) { return BadRequest(exception.Message); }
        }

        [HttpGet("condiciones")]
        public async Task<IActionResult> ListFromOsis()
        {
            try { return Ok(await _paymentTerms.CondicionPagoSP()); }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }
    }
}
