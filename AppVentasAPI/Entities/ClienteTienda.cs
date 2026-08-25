using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class ClienteTienda
    {
        [Key]
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public string? NombreTienda { get; set; }
        public string? Direccion { get; set; }
        public bool Activo { get; set; } = true;

    }
}
