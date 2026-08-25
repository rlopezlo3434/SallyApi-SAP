using AppVentasAPI.Integrations.SAP.DTOs;

namespace AppVentasAPI.Interfaces
{
    public interface IVendedorService
    {
        Task<object> RegistrarListaSAPAsync(List<VendedorSAP> vendedoresSAP);
        Task<object> Datos(string NombreVendedor);
    }
}
