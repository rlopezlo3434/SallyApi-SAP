namespace AppVentasAPI.Integrations.SAP.Orders
{
    public sealed class SapOrderSettings
    {
        public const string SectionName = "SapOrders";

        public string ServiceLayerUrl { get; set; } = string.Empty;
        public string CompanyDatabase { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Language { get; set; } = 25;
        public int TimeoutSeconds { get; set; } = 60;
        public string TipoVenta { get; set; } = "01";
        public int MaxOrderLines { get; set; } = 100;
        public bool TrustServerCertificate { get; set; }
        public SapOrderEndpointSettings Endpoints { get; set; } = new();
    }

    public sealed class SapOrderEndpointSettings
    {
        public string Login { get; set; } = "Login";
        public string Orders { get; set; } = "Orders";
    }
}
