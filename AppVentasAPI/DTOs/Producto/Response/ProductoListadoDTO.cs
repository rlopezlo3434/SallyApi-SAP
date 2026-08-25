namespace AppVentasAPI.DTOs.Producto.Response
{
    public class ProductoListadoDTO
    {
        public string CodOrigen { get; set; }
        public string DescProductoOrigen { get; set; }
        public string DescSapCodigoOrigen { get; set; }
        public decimal? PrecioVenta { get; set; }
    }
}
