using AppVentasAPI.Integrations.SAP.DTOs;

namespace AppVentasAPI.Interfaces
{
    public interface ISapSyncService
    {
        Task<SapSyncResult<AgenciaSAP>> SyncAgencies();
        Task<SapSyncResult<ClienteSAP>> SyncCustomers();
        Task<SapSyncResult<BusinessPartnerConDirecciones>> SyncCustomerAddresses();
        Task<SapSyncResult<CondicionPagoSAP>> SyncPaymentTerms();
        Task<SapSyncResult<ItemConPrecios>> SyncPriceDetails();
        Task<List<ListaPrecioNombreSAP>> GetPriceLists();
        Task<SapSyncResult<PedidoSAP>> SyncOrders();
        Task<SapSyncResult<VendedorSAP>> SyncSalespeople();
        Task<List<PaqueteSAP>> GetPackages();
        Task<PendingOrderSyncResult> SyncPendingOrders();
    }

    public sealed record SapSyncResult<T>(IReadOnlyList<T> Items)
    {
        public int Count => Items.Count;
    }

    public sealed record PendingOrderSyncResult(int Approved, int Rejected, IReadOnlyList<object> Generated);
}
