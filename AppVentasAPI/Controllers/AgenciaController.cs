using AppVentasAPI.Interfaces;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class AgenciaController : ControllerBase
    {
        private readonly ISapSyncService _sapCatalog;
        private readonly IAgenciaService _agencies;

        public AgenciaController(ISapSyncService sapCatalog, IAgenciaService agencies)
        {
            _sapCatalog = sapCatalog;
            _agencies = agencies;
        }

        [HttpGet("sap/registro")]
        public async Task<IActionResult> Sync()
        {
            try
            {
                var result = await _sapCatalog.SyncAgencies();
                return Ok(new { mensaje = "Agencias obtenidas correctamente desde SAP.", cantidad = result.Count, agencias = result.Items });
            }
            catch (Exception exception)
            {
                return BadRequest(new { mensaje = "Error consultando SAP.", detalle = exception.Message, pila = exception.StackTrace });
            }
        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            try { return Ok(await _agencies.ListaAgencias()); }
            catch (Exception exception) { return BadRequest(new { mensaje = "Error.", detalle = exception.Message, pila = exception.StackTrace }); }
        }
    }
}
