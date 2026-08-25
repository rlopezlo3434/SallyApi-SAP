using AppVentasAPI.Interfaces;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class VendedorController : ControllerBase
    {
        private readonly ISapSyncService _sapCatalog;
        private readonly IVendedorService _salespeople;

        public VendedorController(ISapSyncService sapCatalog, IVendedorService salespeople)
        {
            _sapCatalog = sapCatalog;
            _salespeople = salespeople;
        }

        [HttpGet("sap/registro")]
        public async Task<IActionResult> Sync()
        {
            try
            {
                var result = await _sapCatalog.SyncSalespeople();
                return Ok(new { mensaje = "Vendedores obtenidos correctamente desde SAP.", cantidad = result.Count, vendedores = result.Items });
            }
            catch (Exception exception) { return BadRequest(new { mensaje = "Error consultando SAP.", detalle = exception.Message, pila = exception.StackTrace }); }
        }

        [HttpGet("vendedor")]
        public async Task<IActionResult> Get(string nombreVendedor)
        {
            try
            {
                if (string.IsNullOrEmpty(nombreVendedor)) return BadRequest("El token no contiene el nombre de vendedor o el header es inválido.");
                return Ok(await _salespeople.Datos(nombreVendedor));
            }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }
    }
}
