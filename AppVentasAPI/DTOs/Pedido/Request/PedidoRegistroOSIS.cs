namespace AppVentasAPI.DTOs.Pedido.Request
{
    public class PedidoRegistroOSIS
    {
        public string AUX_CODAUX { get; set; }
        public string CPA_CODCPA { get; set; }
        public List<ProductoRegistroOSIS> Productos {  get; set; }
        public string PPC_OBSPED {  get; set; }
        public string? DireccionEntregaOpcional { get; set; }
        public int PPC_FLGENT { get; set; }
    }
}
