using AppVentasAPI.Integrations.SAP.DTOs;

namespace AppVentasAPI.Interfaces
{
    public interface IAgenciaService
    {
        Task<object> RegistrarListaSAPAsync(List<AgenciaSAP> agenciaSAP);
        Task<object> ListaAgencias();
    }
}
