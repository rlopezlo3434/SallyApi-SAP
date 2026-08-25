namespace AppVentasAPI.DTOs.Pedido.Request
{
    public class ClientePrePedido
    {
        public int id {  get; set; }
        public int tienda {  get; set; }
        public int condicion {  get; set; }
        public int paquete {  get; set; }
        public string direccionAdicional {  get; set; }
        public string correoAdicional { get; set; }
    }
}
