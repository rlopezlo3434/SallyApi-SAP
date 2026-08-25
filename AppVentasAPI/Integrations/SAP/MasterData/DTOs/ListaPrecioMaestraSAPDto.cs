using System.Text.Json.Serialization;

namespace AppVentasAPI.Integrations.SAP.MasterData.DTOs
{
    public sealed class ListaPrecioMaestraSAPDto
    {
        [JsonPropertyName("ListNum")]
        public int ListNum { get; set; }

        [JsonPropertyName("ListName")]
        public string ListName { get; set; } = string.Empty;
    }
}
