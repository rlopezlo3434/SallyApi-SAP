using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("CodigoVendedor", Schema = "MASTERLOGIC")]
    public class CodigoVendedor
    {
        [Key]
        public int id { get; set; }
        public string nombreVendedor { get; set; }
        public string codigoVendedor { get; set; }
    }
}
