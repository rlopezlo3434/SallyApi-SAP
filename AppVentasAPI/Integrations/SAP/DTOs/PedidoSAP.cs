namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class PedidoSAP
    {
        public int DocNum { get; set; }
        public string CardCode { get; set; }
        public decimal DocTotal { get; set; }
        public string DocumentStatus { get; set; }
        public DateTime DocDate { get; set; }
        public string Cancelled { get; set; }
    }
}
