using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class PaqueteCondicionPago : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int ClienteCondicionPagoId {  get; set; }
        public ClienteCondicionPago ClienteCondicionPago { get; set; }
        public string? nombre { get; set; }
        public decimal? monto { get; set; }
        public decimal? consumo { get; set; }
    }
}
