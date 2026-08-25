namespace AppVentasAPI.DTOs.Pedido.Request
{
    public class PrePedidoRegistro
    {
        public int id { get; set; }
        public PedidoPrePedido pedido { get; set; }
        public string monto { get; set; }
        public DateTime fecha {  get; set; }
    }
}
