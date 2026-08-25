namespace AppVentasAPI.Entities
{
    public class ProductoPorListaPrecio : BaseEntity
    {
        public int Id { get; set; }
        public int IdListaPrecio {  get; set; }
        public int IdProducto {  get; set; }
        public decimal PrecioUnitario {  get; set; }
    }
}
