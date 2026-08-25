using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.Integrations.SAP.DTOs;

namespace AppVentasAPI.Interfaces
{
    public interface ICondicionPagoService
    {
        Task<object> RegistrarListaSAPAsync(List<CondicionPagoSAP> condicionPagoSAP);
        public Task<object> listCondicionPago();
        Task<List<CondicionesPagoOSIS>> CondicionPagoSP();
    }
}
