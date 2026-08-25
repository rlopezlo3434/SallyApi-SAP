using System.ComponentModel.DataAnnotations;
using AppVentasAPI.Entities.Enums;

namespace AppVentasAPI.Entities
{
    public class Vendedor : BaseEntity
    {
        [Key]
        public int id { get; set; }
        public int idSAP {  get; set; }
        public string? usuario {  get; set; }
        public string? dni { get; set; }
        public string? nombre {  get; set; }
        public string? cargo {  get; set; }
        public string? correo {  get; set; }
        public decimal? avance {  get; set; }
        public decimal? monto {  get; set; }
        public decimal? presupuesto { get; set; }
        public string? foto {  get; set; }
    }
}
