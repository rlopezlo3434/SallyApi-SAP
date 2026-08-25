namespace AppVentasAPI.Entities
{
    public class Agencia : BaseEntity
    {
        public int id {  get; set; }
        public string? code {  get; set; }
        public string? nombre {  get; set; }
        public string? direccion { get; set; }
        public string? ubigeo { get; set; }
        public bool? agencia { get; set; }
    }
}
