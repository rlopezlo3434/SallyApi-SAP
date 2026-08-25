namespace AppVentasAPI.DTOs.Pedido.Response
{
    public class PrecioProducto
    {
        public string PRD_CODPRD { get; set; }
        public int PRD_CANSOL { get; set; }
        public string OBSERVACION_PRODUCTO { get; set; }
        public decimal PRECIO { get; set; }
        public decimal IMPORTE { get; set; }
        public decimal DESCUENTO {  get; set; }
    }
}
