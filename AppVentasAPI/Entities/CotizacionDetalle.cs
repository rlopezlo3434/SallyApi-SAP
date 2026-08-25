namespace AppVentasAPI.Entities
{
    public class CotizacionDetalle : BaseEntity
    {
        public int id {  get; set; }
        public int numCotizacion { get; set; }
        public int linenum {  get; set; }
        public Producto producto {  get; set; }
        public decimal? precio {  get; set; }
        public int? cantidadTotal {  get; set; }
        public int? cantidadAtendida {  get; set; }
    }
}
