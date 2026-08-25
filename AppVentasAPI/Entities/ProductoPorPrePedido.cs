namespace AppVentasAPI.Entities
{
    public class ProductoPorPrePedido : BaseEntity
    {
        public int Id { get; set; }
        public int productoId {  get; set; }
        public Producto producto { get; set; }
        public int prePedidoId { get; set; }
        public PrePedido prePedido { get; set; }
        public int cantidad { get; set; }
    }
}
