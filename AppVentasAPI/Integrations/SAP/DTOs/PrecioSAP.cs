namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class PrecioSAP
    {
        public int? PriceList { get; set; }
        public decimal? Price { get; set; }
        public string? Currency {  get; set; }
        public decimal? AdditionalPrice1 {  get; set; }
        public string? AdditionalCurrency1 { get; set; }
        public decimal? AdditionalPrice2 { get; set; }
        public string? AdditionalCurrency2 { get;set; }
        public int? BasePriceList { get; set; }
        public decimal? Factor {  get; set; }
    }
}
