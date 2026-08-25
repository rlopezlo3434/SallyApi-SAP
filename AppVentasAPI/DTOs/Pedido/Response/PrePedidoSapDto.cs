namespace AppVentasAPI.DTOs.Pedido.Response
{
    public sealed class CrearPrePedidoSapResponseDto
    {
        public Guid PrePedidoId { get; set; }
        public string CodigoPrePedido { get; set; } = string.Empty;
        public string Estado { get; set; } = "BORRADOR";
    }

    public sealed class PrePedidoSapResumenDto
    {
        public Guid Id { get; set; }
        public string? CodigoPrePedido { get; set; }
        public string CodigoCliente { get; set; } = string.Empty;
        public string? NombreCliente { get; set; }
        public int CodigoVendedor { get; set; }
        public DateTime FechaDocumento { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Estado { get; set; } = string.Empty;
        public long? NumeroPedidoSap { get; set; }
        public int CantidadProductos { get; set; }
    }

    public sealed class PrePedidoSapDto
    {
        public Guid Id { get; set; }
        public string? CodigoPrePedido { get; set; }
        public string CodigoCliente { get; set; } = string.Empty;
        public string? NombreCliente { get; set; }
        public int CodigoVendedor { get; set; }
        public int? CodigoCondicionPago { get; set; }
        public DateTime FechaDocumento { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public DateTime? FechaFactura { get; set; }
        public string? Moneda { get; set; }
        public string? Observacion { get; set; }
        public string Estado { get; set; } = string.Empty;
        public long? NumeroPedidoSap { get; set; }
        public int? DocEntrySap { get; set; }
        public string? CodigoCorrelacionSap { get; set; }
        public List<PrePedidoSapDetalleDto> Detalles { get; set; } = new();
    }

    public sealed class PrePedidoSapDetalleDto
    {
        public Guid Id { get; set; }
        public Guid PrePedidoSapId { get; set; }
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
