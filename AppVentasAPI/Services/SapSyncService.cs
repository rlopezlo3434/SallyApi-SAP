using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.Interfaces;
using AppVentasAPI.Interfaces;
using AppVentasAPI.DTOs.Pedido.Response;
using AppVentasAPI.Common.Constants;
using AppVentasAPI.Interfaces;

namespace AppVentasAPI.Services
{
    public sealed class SapSyncService : ISapSyncService
    {
        private readonly ISapClient _sap;
        private readonly IAgenciaService _agencies;
        private readonly IClienteService _customers;
        private readonly ICondicionPagoService _paymentTerms;
        private readonly IListaPrecioService _prices;
        private readonly IPedidoService _orders;
        private readonly IVendedorService _salespeople;

        public SapSyncService(
            ISapClient sap,
            IAgenciaService agencies,
            IClienteService customers,
            ICondicionPagoService paymentTerms,
            IListaPrecioService prices,
            IPedidoService orders,
            IVendedorService salespeople)
        {
            _sap = sap;
            _agencies = agencies;
            _customers = customers;
            _paymentTerms = paymentTerms;
            _prices = prices;
            _orders = orders;
            _salespeople = salespeople;
        }

        public async Task<SapSyncResult<AgenciaSAP>> SyncAgencies()
        {
            List<AgenciaSAP> items = await _sap.GetAllAsync<AgenciaSAP>("BusinessPartners", "CardCode,CardName,Address,ZipCode,U_REY_AGEN", "U_REY_AGEN ne 'N'");
            await _agencies.RegistrarListaSAPAsync(items);
            return new(items);
        }

        public async Task<SapSyncResult<ClienteSAP>> SyncCustomers()
        {
            List<ClienteSAP> items = await _sap.GetAllAsync<ClienteSAP>("BusinessPartners", "CardCode,FederalTaxID,EmailAddress,CardName,ContactPerson,Phone1,Phone2,PriceListNum,CreditLimit,PayTermsGrpCode", "U_REY_AGEN eq 'N'");
            await _customers.RegistrarListaSAPAsync(items);
            return new(items);
        }

        public async Task<SapSyncResult<BusinessPartnerConDirecciones>> SyncCustomerAddresses()
        {
            List<BusinessPartnerConDirecciones> items = await _sap.GetAllAsync<BusinessPartnerConDirecciones>("BusinessPartners", "CardCode,BPAddresses", "U_REY_AGEN eq 'N'");
            await _customers.RegistrarListaTiendasSAPAsync(items);
            return new(items);
        }

        public async Task<SapSyncResult<CondicionPagoSAP>> SyncPaymentTerms()
        {
            List<CondicionPagoSAP> items = await _sap.GetAllAsync<CondicionPagoSAP>("PaymentTermsTypes", "GroupNumber,PaymentTermsGroupName");
            await _paymentTerms.RegistrarListaSAPAsync(items);
            return new(items);
        }

        public async Task<SapSyncResult<ItemConPrecios>> SyncPriceDetails()
        {
            List<ItemConPrecios> items = await _sap.GetAllAsync<ItemConPrecios>("Items", "ItemCode,ItemName,ItemPrices");
            await _prices.RegistrarListaPrecioDetalleSAPAsync(items);
            return new(items);
        }

        public Task<List<ListaPrecioNombreSAP>> GetPriceLists() =>
            _sap.GetAllAsync<ListaPrecioNombreSAP>("PriceLists", "PriceListNo,PriceListName");

        public async Task<SapSyncResult<PedidoSAP>> SyncOrders()
        {
            List<PedidoSAP> items = await _sap.GetAllAsync<PedidoSAP>("Orders", "DocNum,CardCode,DocTotal,DocumentStatus,DocDate,Cancelled");
            await _orders.RegistrarListaSAPAsync(items);
            return new(items);
        }

        public async Task<SapSyncResult<VendedorSAP>> SyncSalespeople()
        {
            List<VendedorSAP> items = await _sap.GetAllAsync<VendedorSAP>("SalesPersons", "SalesEmployeeCode,SalesEmployeeName,Email,Mobile,Active,U_SYP_REYP_TIPO");
            await _salespeople.RegistrarListaSAPAsync(items);
            return new(items);
        }

        public async Task<List<PaqueteSAP>> GetPackages()
        {
            List<PaqueteSAP> items = await _sap.GetAllAsync<PaqueteSAP>("Packages", "PackageNum,PackageName,CustomerCode,PackageAmount,AvailableAmount,PackageType");
            foreach (PaqueteSAP item in items)
                item.Disponible ??= item.PackageAmount - (item.MontoFacturado ?? 0) - (item.MontoPPD ?? 0);
            return items;
        }

        public async Task<PendingOrderSyncResult> SyncPendingOrders()
        {
            List<int> pending = await _orders.ListaPendientesAsync();
            if (pending.Count == 0) return new(0, 0, Array.Empty<object>());

            string draftFilter = string.Join(" or ", pending.Select(id => $"DraftEntry eq {id}"));
            List<ApprovalResult> approvals = await _sap.GetAllAsync<ApprovalResult>("ApprovalRequests", "DraftEntry,Status", $"ObjectType eq '17' and ({draftFilter})");
            List<int> approved = approvals.Where(item => item.Status == SapApprovalStatus.Approved).Select(item => item.DraftEntry).ToList();
            List<int> rejected = approvals.Where(item => item.Status == SapApprovalStatus.Rejected).Select(item => item.DraftEntry).ToList();

            if (rejected.Count > 0) await _orders.EliminarPedidosRechazados(rejected);
            var generated = new List<object>();
            foreach (int draftId in approved) generated.Add(await _orders.GenerarPedidoDesdeDraftAsync(draftId));
            return new(approved.Count, rejected.Count, generated);
        }
    }
}
