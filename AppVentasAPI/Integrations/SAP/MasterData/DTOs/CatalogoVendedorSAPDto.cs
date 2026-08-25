using System.Text.Json.Serialization;

namespace AppVentasAPI.Integrations.SAP.MasterData.DTOs
{
    public sealed class CatalogoVendedorSAPDto
    {
        [JsonPropertyName("Clientes")]
        public IReadOnlyList<ClienteMaestroSAPDto>? Clientes { get; set; }

        [JsonPropertyName("Listas")]
        public IReadOnlyList<ListaPrecioConItemsSAPDto>? Listas { get; set; }
    }

    public sealed class ListaPrecioConItemsSAPDto
    {
        [JsonPropertyName("ListNum")]
        public int ListNum { get; set; }

        [JsonPropertyName("ListName")]
        public string ListName { get; set; } = string.Empty;

        [JsonPropertyName("Items")]
        public IReadOnlyList<ItemPrecioSAPDto>? Items { get; set; }
    }

    public sealed class ItemPrecioSAPDto
    {
        [JsonPropertyName("ListNum")]
        public int ListNum { get; set; }

        [JsonPropertyName("ListName")]
        public string ListName { get; set; } = string.Empty;

        [JsonPropertyName("ItemCode")]
        public string ItemCode { get; set; } = string.Empty;

        [JsonPropertyName("ItemName")]
        public string ItemName { get; set; } = string.Empty;

        [JsonPropertyName("U_SYP_REYP_CODANT")]
        public string? CodigoGenerico { get; set; }

        [JsonPropertyName("SellItem")]
        public string? SellItem { get; set; }

        [JsonPropertyName("Price")]
        public decimal Price { get; set; }

        [JsonPropertyName("Currency")]
        public string? Currency { get; set; }

        [JsonPropertyName("ItmsGrpCod")]
        public int? ItmsGrpCod { get; set; }
    }
}
