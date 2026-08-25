namespace AppVentasAPI.Entities
{
    public class Cotizacion : BaseEntity
    {
        public int Id {  get; set; }
        public int numPaquete { get; set; }
        public int numCotizacion {  get; set; }
    }
}
