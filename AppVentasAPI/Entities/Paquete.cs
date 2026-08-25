namespace AppVentasAPI.Entities
{
    public class Paquete : BaseEntity
    {
        public int Id { get; set; }
        public string? numPaquete {  get; set; }
        public string? nombre {  get; set; }
        public decimal? monto { get; set; }
        public decimal? disponible { get; set; }
        public int clienteId {  get; set; }
        public Cliente cliente {  get; set; }
        public string? tipo { get; set; }
    }
}
