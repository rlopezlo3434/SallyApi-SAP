using Newtonsoft.Json;

namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class VendedorSAP
    {
        public int SalesEmployeeCode { get; set; }
        public string SalesEmployeeName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Active { get; set; }
        public string U_SYP_REYP_TIPO { get; set; }
    }

}
