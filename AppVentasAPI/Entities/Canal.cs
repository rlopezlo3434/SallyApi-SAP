namespace AppVentasAPI.Entities
{
    public class Canal :BaseEntity
    {
        public int Id {  get; set; }
        public string? descripcion { get; set; }
        public int? codigoCanal {  get; set; }
    }
}
