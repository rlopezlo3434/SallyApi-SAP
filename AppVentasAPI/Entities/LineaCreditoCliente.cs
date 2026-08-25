using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class LineaCreditoCliente : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public decimal LineaCredito { get; set; }
        public decimal ConsumoCredito { get; set; }
    }
}
