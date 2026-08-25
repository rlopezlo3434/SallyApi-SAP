using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class ClienteCondicionPago : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public int CodicionPagoId {  get; set; }
        public CondicionPago CondicionPago { get; set; }
    }
}
