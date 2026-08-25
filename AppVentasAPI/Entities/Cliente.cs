using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using AppVentasAPI.Entities.Enums;

namespace AppVentasAPI.Entities
{
    public class Cliente : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? code { get; set; }
        //public TipoDocumento TipoDocumento { get; set; }
        public string? ruc { get; set; }
        public string? correo { get; set; }
        public string? nombre { get; set; }
        public string? personaContacto { get; set; }
        public string? correoContacto { get; set; }
        public string? telefono { get; set; }
        public decimal? lineaCredito { get; set; }
        public decimal? disponibleCredito {  get; set; }
        public string? canal { get; set; }
        public int? vendedorId { get; set; } = 1;
        public Vendedor vendedor { get; set; }
        public string? condicionDefault { get; set; }
        public int? numeroListaPrecio {  get; set; }
        public bool Activo { get; set; } = true;
    }
}
