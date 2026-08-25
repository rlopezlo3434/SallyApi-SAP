using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.Integrations.SAP.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Interfaces
{
    public interface IClienteService
    {
        Task<object> RegistrarListaSAPAsync(List<ClienteSAP> clientesSAP);
        Task<object> RegistrarListaTiendasSAPAsync(List<BusinessPartnerConDirecciones> tiendasSAP);
        Task<ActionResult<object>> ClientesVendedor(string NombreVendedor);
        Task<List<ClientesVendedorOSIS>> ObtenerClientesSP(string vendedor);
        Task<List<DireccionesClienteOSIS>> ObtenerDireccionesSP(string RUC);
    }
}
