using System.ComponentModel.DataAnnotations;

namespace AppVentasAPI.Entities
{
    public class Producto : BaseEntity
    {
        [Key]
        public int id { get; set; }
        public string code {  get; set; } = string.Empty;
        public string nombre {  get; set; } = string.Empty;
        public string imagen {  get; set; } = string.Empty;
        public string generico {  get; set; } = string.Empty;
        public string descripcionGenerico {  get; set; } = string.Empty;
        public string descripcionColores {  get; set; } = string.Empty;
        public bool surtido { get; set; }
        public string activoVenta { get; set; }
        public string tipoPaquete { get; set; } = string.Empty;
        public string familia {  get; set; } = string.Empty;
        public string subFamilia {  get; set; } = string.Empty;
    }
}
