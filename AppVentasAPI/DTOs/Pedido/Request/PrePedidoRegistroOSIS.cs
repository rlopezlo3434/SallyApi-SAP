namespace AppVentasAPI.DTOs.Pedido.Request
{
    public class PrePedidoRegistroOSIS
    {
        public string RUC { get; set; }
        public string NombreCliente {  get; set; }
        public string DireccionEntrega {  get; set; }
        public string CondicionPago { get; set; }
        public string DescripcionCondicionPago { get; set; }
        public string? TipoListaPrecioCodigo { get; set; }
        public string? TipoListaPrecioDescripcion { get; set; }
        public string Observacion { get; set; }
        public string CodigoVendedor { get; set; }
        public string? DireccionEntregaOpcional { get; set; }
        public string? CorreoOpcional { get; set; }
        public string? CorreoVendedor { get; set; }
        public bool RecojoInmediato { get; set; }
        public List<PrePedidoProducto> Productos { get; set; }
    }
}
