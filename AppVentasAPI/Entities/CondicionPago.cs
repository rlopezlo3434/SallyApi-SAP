using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class CondicionPago : BaseEntity
    {
        [Key]
        public int id { get; set; }
        public int? code { get; set; }
        public string? nombre { get; set; }
        public string? detalle { get; set; }
        public bool? paquete { get; set; }
        public int? grupo { get; set; }
    }
}
