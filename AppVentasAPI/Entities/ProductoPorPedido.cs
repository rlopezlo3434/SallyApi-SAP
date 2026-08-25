using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class ProductoPorPedido
    {
        [Key]
        public int Id {  get; set; }
        public int Productoid { get; set; }
        public Producto Producto { get; set; }
        public int Pedidoid {  get; set; }
        public Pedido Pedido { get; set; }
        public int CantidadPedida {  get; set; }

    }
}
