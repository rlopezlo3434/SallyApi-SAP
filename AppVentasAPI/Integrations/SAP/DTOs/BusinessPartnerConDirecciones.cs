namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class BusinessPartnerConDirecciones
    {
        public string CardCode { get; set; }
        public List<DireccionSAP> BPAddresses { get; set; }
    }
}
