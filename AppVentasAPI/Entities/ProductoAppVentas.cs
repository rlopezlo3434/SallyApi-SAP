using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppVentasAPI.Entities
{
    [Table("ProductoAppVentas", Schema = "MASTERLOGIC")]
    public class ProductoAppVentas
    {
        [Key]
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Cod_origen { get; set; }
        public string Desc_producto_Origen { get; set; }
        public string Cod_color { get; set; }
        public string Desc_color_limpio {  get; set; }
        public string Descripcion_sap_codigo_origen {  get; set; }
        public string Descripcion_sap_color {  get; set; }
        public string Codigo_sap_final {  get; set; }
        public string Imagen_url {  get; set; }
    }
}
