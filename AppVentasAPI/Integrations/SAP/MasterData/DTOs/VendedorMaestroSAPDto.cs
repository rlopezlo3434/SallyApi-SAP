using System.Text.Json.Serialization;

namespace AppVentasAPI.Integrations.SAP.MasterData.DTOs
{
    public sealed class VendedorMaestroSAPDto
    {
        [JsonPropertyName("SlpCode")]
        public int SlpCode { get; set; }

        [JsonPropertyName("SlpName")]
        public string SlpName { get; set; } = string.Empty;
    }
}
