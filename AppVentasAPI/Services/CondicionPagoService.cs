using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.Data.Context;
using AppVentasAPI.Entities;
using AppVentasAPI.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AppVentasAPI.Services
{
    public class CondicionPagoService : ICondicionPagoService
    {
        private readonly CoreDBContext _context;
        public CondicionPagoService(CoreDBContext context)
        {
            _context = context;
        }

        public async Task<object> RegistrarListaSAPAsync(List<CondicionPagoSAP> condicionPagoSAP)
        {
            try
            {

                // 🔹 Obtener los códigos de condiciones que ya existen en la BD
                var codigosExistentes = await _context.CondicionPago
                    .Select(c => c.code)
                    .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevasCondiciones = condicionPagoSAP
                    .Where(c => !codigosExistentes.Contains(c.GroupNumber))
                    .Select(c => new CondicionPago
                    {
                        code = c.GroupNumber,
                        nombre = c.PaymentTermsGroupName,
                        detalle = ""
                    })
                    .ToList();

                if (nuevasCondiciones.Any())
                {
                    await _context.CondicionPago.AddRangeAsync(nuevasCondiciones);
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar condiciones de pago SAP: {ex.Message}");
                return false;
            }
        }

        public async Task<object> listCondicionPago()
        {
            try
            {
                var result = await _context.CondicionPago.Where(p => p.grupo == 1).ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                return new object();
            }
        }

        public async Task<List<CondicionesPagoOSIS>> CondicionPagoSP()
        {

            var data = await _context.CondicionesPagoOSIS
                .FromSqlRaw("EXEC CLOUD.dbo.usp_ObtenerCondicionesPago")
                .ToListAsync();

            return data;
        }

    }
}
