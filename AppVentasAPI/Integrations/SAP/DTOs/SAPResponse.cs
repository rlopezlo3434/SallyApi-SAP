using Newtonsoft.Json;

namespace AppVentasAPI.Integrations.SAP.DTOs
{
    public class SAPResponse<T>
    {
        [JsonProperty("value")]
        public List<T> value { get; set; }

        [JsonProperty("@odata.nextLink")]
        public string odataNextLink { get; set; } // 🔹 importante para traer más páginas
    }
}
