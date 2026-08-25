namespace AppVentasAPI.DTOs.Pedido.Response
{
    public class PedidosClienteDTO
    {
        public string id { get; set; }
        public string periodo { get; set; }
        public string ruc {  get; set; }
        public string cliente {  get; set; }
        public string numeroPedido { get; set; }
        public DateTime fechaCreacion { get; set; }
        public string codigo {  get; set; }
        public string producto { get; set; }
        public string color {  get; set; }
        public decimal cantidadSolicitada { get; set; }
        public bool recojoInmediato { get; set; }
        public decimal? cantidadFacturada {  get; set; } = 0;
        public decimal? cantidadSuspendida {  get; set; } = 0;
        public DateTime? fechaAprobacion { get; set; }
        public string estadoPedido { get; set; }

    }
}
