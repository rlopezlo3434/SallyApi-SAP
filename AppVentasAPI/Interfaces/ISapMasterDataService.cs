using AppVentasAPI.Integrations.SAP.MasterData.DTOs;

namespace AppVentasAPI.Interfaces
{
    public interface ISapMasterDataService
    {
        Task<CatalogoVendedorSAPDto> ObtenerCatalogoVendedorSAPAsync(
            int slpCode,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ClienteMaestroSAPDto>> ObtenerClientesSAPAsync(
            int slpCode,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<VendedorMaestroSAPDto>> ObtenerVendedoresSAPAsync(
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ListaPrecioMaestraSAPDto>> ObtenerListasPrecioSAPAsync(
            CancellationToken cancellationToken);
    }
}
