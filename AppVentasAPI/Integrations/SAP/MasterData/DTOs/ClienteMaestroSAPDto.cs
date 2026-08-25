using System.Text.Json.Serialization;

namespace AppVentasAPI.Integrations.SAP.MasterData.DTOs
{
    public sealed class ClienteMaestroSAPDto
    {
        [JsonPropertyName("CardCode")]
        public string CardCode { get; set; } = string.Empty;

        [JsonPropertyName("CardName")]
        public string CardName { get; set; } = string.Empty;

        [JsonPropertyName("ListNum")]
        public int? ListNum { get; set; }

        [JsonPropertyName("Address")]
        public string? Address { get; set; }

        [JsonPropertyName("SlpCode")]
        public int SlpCode { get; set; }
    }
}
