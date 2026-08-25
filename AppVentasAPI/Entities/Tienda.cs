namespace AppVentasAPI.Entities
{
    public class Tienda : BaseEntity
    {
        public int Id { get; set; }
        public string? code {  get; set; }
        public string? nombre {  get; set; }
        public string? direccion {  get; set; }
        public int clienteId {  get; set; }
        public Cliente cliente { get; set; }
        public string? ubigeo {  get; set; }
        public bool activo {  get; set; }
    }
}
