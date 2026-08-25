namespace AppVentasAPI.DTOs.Pedido.Request
{
    public sealed class GuardarPrePedidoSapRequest
    {
        public Guid? Id { get; set; }
        public string CodigoCliente { get; set; } = string.Empty;
        public string? NombreCliente { get; set; }
        public int CodigoVendedor { get; set; }
        public int? CodigoCondicionPago { get; set; }
        public string? Moneda { get; set; }
        public string? Observacion { get; set; }
        public List<GuardarPrePedidoSapDetalleRequest> Productos { get; set; } = new();
    }

    public sealed class GuardarPrePedidoSapDetalleRequest
    {
        public Guid? Id { get; set; }
        public Guid? PrePedidoSapId { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string? CodigoGenerico { get; set; }
        public string? DescripcionProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal? Precio { get; set; }
        public string? Moneda { get; set; }
        public int? ListNum { get; set; }
        public string? ObservacionProducto { get; set; }
    }
}
