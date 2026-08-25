using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("PrePedido", Schema = "MASTERLOGIC")]
    public class PrePedido
    {
        [Key]
        public int id { get; set; }
        public string RUC {  get; set; }
        public string CondicionPago { get; set; }
        public string Observacion {  get; set; }
        public string CodigoVendedor {  get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Estado {  get; set; }
        public string NombreCliente { get; set; }
        public string DireccionEntrega { get; set; }
        public string DescripcionCondicionPago { get; set; }
        public string? TipoListaPrecioCodigo { get; set; }
        public string? TipoListaPrecioDescripcion { get; set; }
        public string? DireccionEntregaOpcional { get; set; }
        public string? CorreoOpcional { get; set; }
        public bool RecojoInmediato { get; set; }
        public ICollection<PrePedidoDetalle> Detalles { get; set; }
    }
}
