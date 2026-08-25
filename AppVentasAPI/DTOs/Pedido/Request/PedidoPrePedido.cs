namespace AppVentasAPI.DTOs.Pedido.Request
{
    public class PedidoPrePedido
    {
        public ClientePrePedido cliente {  get; set; }
        public ProductoPrePedido productos {  get; set; }
        public string observacion {  get; set; }
        public int recojoInmediato {  get; set; }
    }
}
