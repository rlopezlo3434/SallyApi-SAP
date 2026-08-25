using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    public class ListaPrecioDetalle : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // 🔹 FK real
        public int listaPrecioId { get; set; }

        [ForeignKey(nameof(listaPrecioId))]
        public ListaPrecio listaPrecio { get; set; }

        public int listaPrecioNumero { get; set; }

        public int productoId { get; set; }
        public Producto producto { get; set; }

        public decimal? precio { get; set; }
        public int empaque { get; set; }
        public int bulto { get; set; }
    }

}
