using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Integrations.SAP.Orders
{
    public sealed class SapOrderRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string CodigoCliente { get; set; } = string.Empty;
        [Required]
        public DateTime FechaDocumento { get; set; }
        [Required]
        public DateTime FechaVencimiento { get; set; }
        [Required]
        public DateTime FechaFactura { get; set; }
        [Range(0, int.MaxValue)]
        public int CodigoVendedor { get; set; }
        [Range(0, int.MaxValue)]
        public int CodigoCondicionPago { get; set; }
        [Required]
        [StringLength(10, MinimumLength = 1)]
        public string Moneda { get; set; } = string.Empty;
        [Required]
        [MinLength(1)]
        public List<SapOrderProductRequest> Productos { get; set; } = new();
    }

    public sealed class SapOrderProductRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string CodigoProducto { get; set; } = string.Empty;
        [Range(typeof(decimal), "0.0000001", "79228162514264337593543950335")]
        public decimal Cantidad { get; set; }
    }

    public sealed class SapOrderResponse
    {
        public bool Exitoso { get; set; }
        public string? Mensaje { get; set; }
        public int? DocEntry { get; set; }
        public int? DocNum { get; set; }
        public string? CodigoCorrelacion { get; set; }
        public string? CodigoSap { get; set; }
        public string? Detalle { get; set; }
    }
}
