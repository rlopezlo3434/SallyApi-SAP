namespace AppVentasAPI.Entities
{
    public class Empaque :BaseEntity
    {
        public int Id { get; set; }
        public string? empaque {  get; set; }
        public string? bulto { get; set; }
        public Producto producto { get; set; }
        public Canal canal { get; set; }
    }
}
