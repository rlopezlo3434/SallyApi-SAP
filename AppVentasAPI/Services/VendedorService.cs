using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.Data.Context;
using AppVentasAPI.Entities;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AppVentasAPI.Services
{
    public class VendedorService : IVendedorService
    {
        public readonly CoreDBContext _context;

        public VendedorService(CoreDBContext context)
        {
            _context = context;
        }

        public async Task<object> RegistrarListaSAPAsync(List<VendedorSAP> vendedoresSAP)
        {
            try
            {
                // 🔹 Obtener los códigos de vendedores que ya existen en la BD
                var codigosExistentes = await _context.Vendedor
                    .Select(c => c.idSAP)
                    .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevosVendedores = vendedoresSAP
                    .Where(c => !codigosExistentes.Contains(c.SalesEmployeeCode))
                    .Select(c => new Vendedor
                    {
                        idSAP = c.SalesEmployeeCode,
                        dni = "12345678",
                        nombre = c.SalesEmployeeName,
                        cargo = "",
                        correo = c.Email,
                        avance = 0,
                        monto = 0,
                        presupuesto = 0,
                        foto = ""
                    })
                    .ToList();

                if (nuevosVendedores.Any())
                {
                    await _context.Vendedor.AddRangeAsync(nuevosVendedores);
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar vendedores SAP: {ex.Message}");
                return false;
            }
        }

        public async Task<DatosVendedorOSIS> ObtenerVendedorSP(string vendedor)
        {
            var codigoVendedor = await _context.CodigoVendedor.Where(p => p.nombreVendedor == vendedor).Select(p => p.codigoVendedor).FirstOrDefaultAsync();

            var param = new SqlParameter("@VendedorCodigo", codigoVendedor);

            var data = _context.DatosVendedorOSIS
                .FromSqlRaw("EXEC CLOUD.dbo.usp_ObtenerDatosVendedor @VendedorCodigo", param)
                .AsNoTracking()
                .AsEnumerable()
                .FirstOrDefault();

            return data;
        }

        public async Task<object> Datos(string NombreVendedor)
        {
            try
            {
                var productosPlano = await ObtenerVendedorSP(NombreVendedor);

                
                  if (productosPlano.presupuesto > 0)
                  {
                    productosPlano.avance = Math.Round((productosPlano.monto / productosPlano.presupuesto) * 100, 2);
                  }
                    else
                    {
                    productosPlano.avance = 0;
                    }

                return productosPlano;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los datos del vendedor", ex);
            }
        }


        public async Task<ActionResult<object>> ClientesVendedor(string NombreVendedor)
        {
            var clientes2 = await _context.Cliente.Select(p => new
            {
                p.Id,
                p.ruc,
                p.nombre
            }).ToListAsync();

            return clientes2;

        }

        public async Task<ActionResult<object>> PedidosVendedor(string NombreVendedor)
        {
            try
            {
                int idVendedor = 2;
                DateTime fechaActual = DateTime.UtcNow;
                var pedidos = await _context.ProductoPorPedidos
                    .AsNoTracking()
                    .Where(p => p.Pedido.id == idVendedor)
                    .Select(p => new
                    {
                        p.Pedido.id
                    }).ToListAsync();

                return new { pedidos };

            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los datos del vendedor", ex);
            }
            
        }
    }
}
