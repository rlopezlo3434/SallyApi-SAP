namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class ClienteSAP
    {
        public string CardCode { get; set; }
        public string FederalTaxID { get; set; }
        public string EmailAddress { get; set; }
        public string CardName { get; set; }
        public string ContactPerson {  get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public int PriceListNum {  get; set; }
        public decimal? CreditLimit { get; set; }
        public int? PayTermsGrpCode { get; set; }
    }
}
