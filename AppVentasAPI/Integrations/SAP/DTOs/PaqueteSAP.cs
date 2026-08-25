namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class PaqueteSAP
    {
        public int PackageNum { get; set; }             
        public string PackageName { get; set; }         
        public string CustomerCode { get; set; }        
        public decimal PackageAmount { get; set; }      
        public decimal? Disponible { get; set; }        
        public decimal? MontoFacturado { get; set; }    
        public decimal? MontoPPD { get; set; }          
        public string PackageType { get; set; }         
    }
}
