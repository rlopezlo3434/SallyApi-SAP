using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("ProductosSurtidosAppVenta", Schema = "MASTERLOGIC")]
    public class ProductosSurtidosAppVenta
    {
        public int id { get; set; }
        public string codigo {  get; set; }
        public bool activo {  get; set; }
    }
}
