using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.Data.Context;
using AppVentasAPI.Entities;
using AppVentasAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppVentasAPI.Services
{
    public class AgenciaService : IAgenciaService
    {
        private readonly CoreDBContext _context;
        public AgenciaService(CoreDBContext context)
        {
            _context = context;
        }

        public async Task<object> RegistrarListaSAPAsync(List<AgenciaSAP> agenciaSAP)
        {
            try
            {
                // 🔹 Obtener los códigos de condiciones que ya existen en la BD
                var codigosExistentes = await _context.Agencia
                    .Select(c => c.code)
                    .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevasAgencias = agenciaSAP
                    .Where(c => !codigosExistentes.Contains(c.CardCode))
                    .Select(c => new Agencia
                    {
                        code = c.CardCode,
                        nombre = c.CardName,
                        direccion = c.Address,
                        ubigeo = c.ZipCode,
                        agencia = true
                    })
                    .ToList();

                if (nuevasAgencias.Any())
                {
                    await _context.Agencia.AddRangeAsync(nuevasAgencias);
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

        public async Task<object> ListaAgencias()
        {
            var agencias = await _context.Agencia.Select(p => new
            {
                p.id,
                p.code,
                p.nombre,
                p.direccion,
                p.ubigeo,
                p.agencia
            }).ToListAsync();

            return agencias;
        }
    }
}
