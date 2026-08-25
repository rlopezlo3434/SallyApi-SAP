namespace AppVentasAPI.DTOs.Pedido.Response
{
    public class PrePedidoListadoDTO
    {
        public int Id { get; set; }
        public string RUC { get; set; }
        public string Cliente {  get; set; }
        public DateTime FechaCreacion { get; set; }
        public int CantidadProductos { get; set; }
        public string Estado {  get; set; }
        public bool RecojoInmediato { get; set; }
    }
}
