namespace AppVentasAPI.DTOs.Pedido.Response
{
    public class ProductosPedidoClienteDTO
    {
        public string producto {  get; set; }
        public string codigo { get; set; }
        public string color {  get; set; } = string.Empty;
        public decimal cantidadSolicitada {  get; set; }
        public decimal? cantidadFacturada { get; set; } = 0;
        public decimal? cantidadSuspendida { get; set; } = 0;
    }
}
