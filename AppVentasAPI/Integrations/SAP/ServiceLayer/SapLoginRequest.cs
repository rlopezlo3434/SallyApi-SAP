using System.Text.Json.Serialization;

namespace AppVentasAPI.Integrations.SAP.ServiceLayer
{
    public sealed class SapLoginRequest
    {
        [JsonPropertyName("CompanyDB")]
        public string CompanyDb { get; init; } = string.Empty;

        [JsonPropertyName("UserName")]
        public string UserName { get; init; } = string.Empty;

        [JsonPropertyName("Password")]
        public string Password { get; init; } = string.Empty;

        [JsonPropertyName("Language")]
        public int Language { get; init; }
    }
}
