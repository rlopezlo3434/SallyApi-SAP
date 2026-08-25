namespace AppVentasAPI.Integrations.SAP
{
    public sealed class SapSettings
    {
        public const string SectionName = "Sap";
        public string ServiceLayerUrl { get; set; } = string.Empty;
        public string CompanyDatabase { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string WorkOrderRegistrationUrl { get; set; } = string.Empty;
        public string WorkOrderStatusUrl { get; set; } = string.Empty;
        public string WorkOrderResourcesUrl { get; set; } = string.Empty;
    }
}
