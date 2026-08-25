using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class Pedido : BaseEntity
    {
        [Key]
        public int id { get; set; }
        public string? numPedido {  get; set; }
        public string? decision {  get; set; }
        public string? cliente { get; set; }
        public int? items { get; set; }
        public decimal? monto {  get; set; }
        public decimal? avance { get; set; }
        public string? situacion {  get; set; }
        public int estado {  get; set; }
        public string? draftEntry { get; set; }
    }
}
