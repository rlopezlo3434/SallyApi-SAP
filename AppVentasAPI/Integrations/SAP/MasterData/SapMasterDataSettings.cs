namespace AppVentasAPI.Integrations.SAP.MasterData
{
    public sealed class SapMasterDataSettings
    {
        public const string SectionName = "SapMasterData";

        public string BaseUrl { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; } = 60;
    }
}
