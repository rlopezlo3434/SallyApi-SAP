using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("PrePedidoSapDetalle", Schema = "dbo")]
    public sealed class PrePedidoSapDetalle
    {
        [Key]
        public Guid Id { get; set; }
        public Guid PrePedidoSapId { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string? CodigoGenerico { get; set; }
        public string? DescripcionProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal? Precio { get; set; }
        public string? Moneda { get; set; }
        public int? ListNum { get; set; }
        public string? ObservacionProducto { get; set; }
        public PrePedidoSap PrePedidoSap { get; set; } = null!;
    }
}
