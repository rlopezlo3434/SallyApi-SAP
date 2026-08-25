using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Integrations.OSIS.DTOs
{
    public class ProductoListadoOSIS
    {
        public string CodOrigen { get; set; }
        public string DescProductoOrigen { get; set; }
        public string DescSapCodigoOrigen { get; set; }
        public decimal? PrecioVenta { get; set; }
        public decimal? MontoDescuento { get; set; }
        public decimal? PrecioVentaFinal { get; set; }
        public int? CantidadEmpaque {  get; set; }
        public int? CantidadBulto {  get; set; }

        [NotMapped]
        public bool PermiteDistribucionEmpaque { get; set; } = true;

        [NotMapped]
        public bool Disponible => PrecioVentaFinal.GetValueOrDefault() > 0;

        [NotMapped]
        public string? MotivoNoDisponible => Disponible
            ? null
            : "El producto está descontinuado para esta lista de precios o no se encuentra en la lista de precios del cliente.";
    }
}
