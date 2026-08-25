namespace AppVentasAPI.DTOs.Pedido.Response
{
    public class PedidosClienteResponseDTO
    {
        public string id {  get; set; }
        public string periodo { get; set; }
        public string ruc {  get; set; }
        public string cliente {  get; set; }
        public string numeroPedido {  get; set; }
        public string fechaCreacion { get; set; }
        public bool recojoInmediato { get; set; }
        public string? fechaAprobacion { get; set; }
        public int estadoPedido { get; set; }
        public bool aprobado { get; set; }
        public List<ProductosPedidoClienteDTO> productos { get; set; }
    }
}
