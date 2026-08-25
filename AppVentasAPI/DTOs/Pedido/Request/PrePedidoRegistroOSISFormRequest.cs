namespace AppVentasAPI.DTOs.Pedido.Request
{
    public class PrePedidoRegistroOSISFormRequest
    {
        public string PedidoJson { get; set; } = string.Empty;
        public IFormFile Pdf { get; set; }
        public string? NumeroPedido { get; set; }
    }
}
