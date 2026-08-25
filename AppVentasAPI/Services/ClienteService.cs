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
    public class ClienteService : IClienteService
    {
        private readonly CoreDBContext _context;
        public ClienteService(CoreDBContext context)
        {
            _context = context;
        }
        
        public async Task<object> RegistrarListaSAPAsync(List<ClienteSAP> clientesSAP)
        {
            try
            {

                // 🔹 Obtener los códigos de clientes que ya existen en la BD
                var codigosExistentes = await _context.Cliente
                    .Select(c => c.code)
                    .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevosClientes = clientesSAP
                    .Where(c => !codigosExistentes.Contains(c.CardCode))
                    .Select(c => new Cliente
                    {
                        code = c.CardCode,
                        ruc = c.FederalTaxID,
                        nombre = c.CardName,
                        correo = c.EmailAddress,
                        personaContacto = c.ContactPerson,
                        telefono = c.Phone1 + c.Phone2,
                        lineaCredito = c.CreditLimit,
                        disponibleCredito = 0,
                        canal = "",
                        vendedorId = 1,
                        numeroListaPrecio = c.PriceListNum,
                        condicionDefault = c.PayTermsGrpCode.ToString()
                    })
                    .ToList();

                if (nuevosClientes.Any())
                {
                    await _context.Cliente.AddRangeAsync(nuevosClientes);
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar clientes SAP: {ex.Message}");
                return false;
            }
        }

        public async Task<object> RegistrarListaTiendasSAPAsync(List<BusinessPartnerConDirecciones> tiendasSAP)
        {
            try
            {
                // 🔹 Obtener todos los clientes de la BD (para asociarlos)
                var clientesExistentes = await _context.Cliente.ToListAsync();

                // 🔹 Obtener los códigos de tiendas ya existentes (para evitar duplicados)
                var codigosTiendasExistentes = await _context.Tiendas
                    .Select(t => t.code)
                    .ToListAsync();

                var nuevasTiendas = new List<Tienda>();

                foreach (var tiendaSAP in tiendasSAP)
                {
                    // Buscar el cliente asociado
                    var cliente = clientesExistentes.FirstOrDefault(c => c.code == tiendaSAP.CardCode);
                    if (cliente == null) continue; // Si el cliente no existe, saltar

                    // Recorrer cada dirección del socio de negocios
                    foreach (var dir in tiendaSAP.BPAddresses)
                    {
                        // Crear un código único para la tienda, por ejemplo: C0001-Fiscal
                        string codigoTienda = $"{tiendaSAP.CardCode}-{dir.AddressName}";

                        if (codigosTiendasExistentes.Contains(codigoTienda))
                            continue; // Ya existe, no registrar duplicado

                        nuevasTiendas.Add(new Tienda
                        {
                            code = codigoTienda,
                            nombre = dir.AddressName,
                            direccion = $"{dir.Street}, {dir.City}",
                            ubigeo = dir.Country, // O ajusta según tu campo
                            clienteId = cliente.Id,
                            activo = true
                        });
                    }
                }

                if (nuevasTiendas.Any())
                {
                    await _context.Tiendas.AddRangeAsync(nuevasTiendas);
                    await _context.SaveChangesAsync();
                }

                return new
                {
                    exito = true,
                    mensaje = $"Se registraron {nuevasTiendas.Count} tiendas nuevas."
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al registrar tiendas SAP: {ex.Message}");
                return new
                {
                    exito = false,
                    mensaje = "Error al registrar tiendas SAP",
                    detalle = ex.Message
                };
            }
        }

        public async Task<List<ClientesVendedorOSIS>> ObtenerClientesSP(string vendedor)
        {
            var codigoVendedor = await _context.CodigoVendedor.Where(p => p.nombreVendedor == vendedor).Select(p => p.codigoVendedor).FirstOrDefaultAsync();

            var param = new SqlParameter("@VendedorCodigo", codigoVendedor);

            var data = await _context.ClientesVendedorOSIS
                .FromSqlRaw("EXEC CLOUD.dbo.usp_ObtenerDatosVendedorClientesConListaPrecio @VendedorCodigo", param)
                .ToListAsync();

            return data;
        }

        public async Task<List<DireccionesClienteOSIS>> ObtenerDireccionesSP(string RUC)
        {
            var param = new SqlParameter("@Codigo", RUC);

            var data = await _context.DireccionesClienteOSIS
                .FromSqlRaw("EXEC CLOUD.dbo.usp_ObtenerDatosClientesTiendas @Codigo", param)
                .ToListAsync();

            return data;
        }


        public async Task<ActionResult<object>> ClientesVendedor(string NombreVendedor)
        {
            var clientes = await (
                from cli in _context.Cliente
                join ven in _context.Vendedor on cli.vendedorId equals ven.id
                where ven.usuario == NombreVendedor
                select new
                {
                    id = cli.Id,
                    ruc = cli.code,
                    nombre = cli.nombre,
                    listaPrecio = cli.numeroListaPrecio,
                    lineaCredito = cli.lineaCredito,
                    consumoCredito = cli.disponibleCredito,

                    tiendas = _context.Tiendas
                        .Where(t => t.clienteId == cli.Id && t.activo && t.nombre.Contains("ALMACEN"))
                        .Select(t => new
                        {
                            id = t.Id,
                            nombre = t.nombre,
                            direccion = t.direccion
                        })
                        .ToList(),

                    condicionPago = (
                        from cp in _context.CondicionPago
                        where cp.grupo == 1 
                        select new
                        {
                            id = cp.id,
                            nombre = cp.nombre,
                            detalle = cp.detalle,
                            flagPaquete = cp.paquete,
                            paquetes = cp.paquete == true
                                ? _context.Paquetes
                                    .Where(pcp => pcp.clienteId == cli.Id)
                                    .Select(pcp => new
                                    {
                                        id = pcp.Id,
                                        numeroPaquete = pcp.numPaquete,
                                        nombre = pcp.nombre,
                                        monto = pcp.monto,
                                        disponible = pcp.disponible,
                                        tipo = pcp.tipo
                                    })
                                    .ToList()
                                : null
                        }
                    ).ToList(),
                    notasCredito = (_context.NotaCredito.Where(p => p.clienteId == cli.Id).Select(p => new
                        {
                            p.Id,
                            p.codigo,
                            p.descripcion,
                            p.monto,
                            p.disponible,
                            p.activo,
                            p.FechaRegistro
                        }).ToList()
                    )
                }
            ).ToListAsync();

            return new { clientes };
        }

        

    }
}
