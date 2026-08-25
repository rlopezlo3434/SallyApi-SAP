using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class ListaPrecioController : ControllerBase
    {
        private readonly ISapSyncService _sapCatalog;

        public ListaPrecioController(ISapSyncService sapCatalog) => _sapCatalog = sapCatalog;

        [HttpGet("listas-precios")]
        public async Task<IActionResult> SyncDetails()
        {
            try
            {
                var result = await _sapCatalog.SyncPriceDetails();
                return Ok(new { mensaje = "Pedidos obtenidos correctamente desde SAP.", cantidad = result.Count });
            }
            catch (Exception exception) { return BadRequest(new { mensaje = "Error consultando SAP.", detalle = exception.Message, pila = exception.StackTrace }); }
        }

        [HttpGet("nombres-listas-precios")]
        public async Task<IActionResult> GetNames()
        {
            try { return Ok(await _sapCatalog.GetPriceLists()); }
            catch (Exception exception) { return BadRequest(new { mensaje = "Error al conectar a SAP.", detalle = exception.Message }); }
        }
    }
}
