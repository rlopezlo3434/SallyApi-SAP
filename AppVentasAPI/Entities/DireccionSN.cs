namespace AppVentasAPI.Entities
{
    public class DireccionSN : BaseEntity
    {
        public int Id { get; set; }
        public int code {  get; set; }
        public string direccion { get; set; }
        public string nombre { get; set; }
        public int tipo { get; set; }
        public string ubigeo {  get; set; }
    }
}
