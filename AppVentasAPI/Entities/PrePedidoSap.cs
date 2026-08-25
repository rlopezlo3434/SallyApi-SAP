using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("PrePedidoSap", Schema = "dbo")]
    public sealed class PrePedidoSap
    {
        [Key]
        public Guid Id { get; set; }
        public string? CodigoPrePedido { get; set; }
        public string CodigoCliente { get; set; } = string.Empty;
        public string? NombreCliente { get; set; }
        public int CodigoVendedor { get; set; }
        public int? CodigoCondicionPago { get; set; }
        public DateTime FechaDocumento { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public DateTime? FechaFactura { get; set; }
        public string? Moneda { get; set; }
        public string? Observacion { get; set; }
        public string Estado { get; set; } = "BORRADOR";
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public long? NumeroPedidoSap { get; set; }
        public int? DocEntrySap { get; set; }
        public string? CodigoCorrelacionSap { get; set; }
        public ICollection<PrePedidoSapDetalle> Detalles { get; set; } = new List<PrePedidoSapDetalle>();
    }
}
