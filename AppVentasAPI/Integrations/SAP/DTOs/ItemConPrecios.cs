namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class ItemConPrecios
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public List<PrecioSAP> ItemPrices { get; set; }
    }
}
