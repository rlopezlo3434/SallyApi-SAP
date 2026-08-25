using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("ProductosSinDistribucionEmpaqueAppVenta", Schema = "MASTERLOGIC")]
    public class ProductoSinDistribucionEmpaqueAppVenta
    {
        [Key]
        [Column("codigo")]
        public string Codigo { get; set; }

        [Column("descripcion")]
        public string Descripcion { get; set; }

        [Column("cantidadEmpaque")]
        public int CantidadEmpaque { get; set; }

        [Column("cantidadBulto")]
        public int CantidadBulto { get; set; }

        [Column("activo")]
        public bool Activo { get; set; }
    }
}
