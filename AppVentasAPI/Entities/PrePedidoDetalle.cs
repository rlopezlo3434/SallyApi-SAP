using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("PrePedidoDetalle", Schema = "MASTERLOGIC")]
    public class PrePedidoDetalle
    {
        [Key]
        public int Id { get; set; }
        public int PrePedidoId { get; set; }
        public string ProductoId { get; set; }
        public string Color { get; set; }
        public int Cantidad { get; set; }
        public string ObservacionProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public string CodigoSap { get; set; }
        public decimal Precio { get; set; }
        public int CantidadEmpaque { get; set; }
        public int CantidadBulto { get; set; }
        public bool? DistribucionEmpaque { get; set; }
        public int? CantidadEmpaquesDistribucion { get; set; }
        public PrePedido PrePedido { get; set; }
    }
}
