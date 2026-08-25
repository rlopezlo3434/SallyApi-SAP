namespace AppVentasAPI.DTOs.Pedido.Response
{
    public class PrePedidoProductoDTO
    {
        public string ProductoId { get; set; }
        public string Color { get; set; }
        public int Cantidad { get; set; }
        public string ObservacionProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public string CodigoSap { get; set; }
        public decimal Precio { get; set; }
        public int CantidadEmpaque { get; set; }
        public int CantidadBulto { get; set; }
        public bool? DistribucionEmpaque { get; set; }
        public int? CantidadEmpaquesDistribucion { get; set; }
    }
}
