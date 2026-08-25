using Microsoft.AspNetCore.SignalR.Protocol;

namespace AppVentasAPI.Integrations.OSIS.DTOs
{
    public class PedidosVendedorOSIS
    {
        public string identificador { get; set; }
        public string id { get; set; }
        public string estado { get; set; }
        public string situacionCodigo { get; set; }
        public string situacion { get; set; }
        public string ruc { get; set; }
        public string cliente { get; set; }
        public int items { get; set; }
        public decimal monto { get; set; }
        public decimal avance { get; set; }
        public int cerrado { get; set; }
        public DateTime fechaRegistro { get; set; }
    }
}
