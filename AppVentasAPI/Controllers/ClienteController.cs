using AppVentasAPI.Interfaces;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class ClienteController : ControllerBase
    {
        private readonly ISapSyncService _sapCatalog;
        private readonly IClienteService _customers;

        public ClienteController(ISapSyncService sapCatalog, IClienteService customers)
        {
            _sapCatalog = sapCatalog;
            _customers = customers;
        }

        [HttpGet("sap/registro")]
        public async Task<IActionResult> Sync()
        {
            try
            {
                var result = await _sapCatalog.SyncCustomers();
                return Ok(new { mensaje = "Clientes obtenidos correctamente desde SAP.", cantidad = result.Count, clientes = result.Items });
            }
            catch (Exception exception)
            {
                return BadRequest(new { mensaje = "Error consultando SAP.", detalle = exception.Message, pila = exception.StackTrace });
            }
        }

        [HttpGet("sap/registro/tiendas")]
        public async Task<IActionResult> SyncAddresses()
        {
            try
            {
                var result = await _sapCatalog.SyncCustomerAddresses();
                return Ok(new { mensaje = "Direcciones obtenidos correctamente desde SAP.", cantidad = result.Count, direcciones = result.Items });
            }
            catch (Exception exception)
            {
                return BadRequest(new { mensaje = "Error consultando SAP.", detalle = exception.Message, pila = exception.StackTrace });
            }
        }

        [HttpGet("clientes")]
        public async Task<IActionResult> BySalesperson(string nombreVendedor)
        {
            try
            {
                if (string.IsNullOrEmpty(nombreVendedor)) return BadRequest("El token no contiene el nombre de vendedor o el header es inválido.");
                return Ok(await _customers.ObtenerClientesSP(nombreVendedor));
            }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }

        [HttpGet("cliente/direccion")]
        public async Task<IActionResult> Addresses(string RUC)
        {
            try { return Ok(await _customers.ObtenerDireccionesSP(RUC)); }
            catch (Exception exception) { return StatusCode(500, $"Error al obtener el listado de pedidos: {exception.Message}"); }
        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            try { return Ok(await _customers.ClientesVendedor("renzo.lopez")); }
            catch (Exception exception) { return BadRequest(new { mensaje = "Error.", detalle = exception.Message, pila = exception.StackTrace }); }
        }

        [HttpGet("paquetes")]
        public async Task<IActionResult> Packages()
        {
            try { return Ok(await _sapCatalog.GetPackages()); }
            catch (Exception exception) { return BadRequest(new { mensaje = "Error consultando paquetes desde SAP.", detalle = exception.Message, pila = exception.StackTrace }); }
        }
    }
}
