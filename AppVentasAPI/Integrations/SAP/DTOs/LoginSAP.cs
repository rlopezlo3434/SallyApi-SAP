namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class LoginSAP
    {
        public string CompanyDB { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public int Language { get; set; }
    }
}
