using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class PresupuestoVendedor : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int VendedorId { get; set; }
        public Vendedor Vendedor { get; set; }
        public decimal Presupuesto { get; set; }
        public DateTime Periodo { get; set; }
    }
}
