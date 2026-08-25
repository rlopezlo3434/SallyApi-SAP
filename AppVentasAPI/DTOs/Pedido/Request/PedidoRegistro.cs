using AppVentasAPI.DTOs.Cliente.Request;
using AppVentasAPI.DTOs.Producto.Request;

namespace AppVentasAPI.DTOs.Pedido.Request
{
    public class PedidoRegistro
    {
        // Usuario del aplicativo de ventas que registra el pedido.
        public string NombreVendedor { get; set; } = string.Empty;
        public ClienteRegistro Cliente { get; set; }
        public List<ProductoRegistro> Productos { get; set; }
        public string? Observacion { get; set; }
        public string RecojoInmediato { get; set; }
    }
}
