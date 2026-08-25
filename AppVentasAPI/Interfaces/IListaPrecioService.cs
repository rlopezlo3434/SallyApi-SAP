using AppVentasAPI.Integrations.SAP.DTOs;

namespace AppVentasAPI.Interfaces
{
    public interface IListaPrecioService
    {
        Task<object> RegistrarListaPrecioSAPAsync(List<ListaPrecioNombreSAP> listaPrecioSAP);
        Task<object> RegistrarListaPrecioDetalleSAPAsync(List<ItemConPrecios> listaPrecioSAP);
    }
}
