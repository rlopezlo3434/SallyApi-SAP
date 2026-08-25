namespace AppVentasAPI.DTOs.Producto.Response
{
    public class ColoresListadoProductoDTO
    {
        public int Id { get; set; }
        public string CodColor {  get; set; }
        public string DescColorLimpio { get; set; }
        public string DescripcionSapColor {  get; set; }
        public string CodigoSapFinal {  get; set; }
        public string ImagenUrl {  get; set; }
        public bool Surtido {  get; set; }
    }
}
