using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.Data.Context;
using AppVentasAPI.Entities;
using AppVentasAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AppVentasAPI.Services
{
    public class ListaPrecioService : IListaPrecioService
    {
        public readonly CoreDBContext _context;

        public ListaPrecioService(CoreDBContext context)
        {
            _context = context;
        }

        public async Task<object> RegistrarListaPrecioSAPAsync(List<ListaPrecioNombreSAP> listaPrecioSAP)
        {
            try
            {

                // 🔹 Obtener los códigos de lista de precios que ya existen en la BD
                var codigosExistentes = await _context.ListaPrecio
                    .Select(c => c.numero)
                    .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevasCondiciones = listaPrecioSAP
                    .Where(c => !codigosExistentes.Contains(c.PriceListNo))
                    .Select(c => new ListaPrecio
                    {
                        numero = c.PriceListNo,
                        descripcion = c.PriceListName
                    })
                    .ToList();

                if (nuevasCondiciones.Any())
                {
                    await _context.ListaPrecio.AddRangeAsync(nuevasCondiciones);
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

        public async Task<object> RegistrarListaPrecioDetalleSAPAsync(List<ItemConPrecios> listaPrecioSAP)
        {
            try
            {

                // 🔹 Obtener los códigos de lista de precios que ya existen en la BD
                var listasExistentes = await _context.ListaPrecio
                   .Select(lp => new { lp.numero, lp.id })
                   .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevasListas = listaPrecioSAP
                    .SelectMany(i => i.ItemPrices)
                    .Where(p => p.PriceList.HasValue)
                    .Select(p => p.PriceList.Value)
                    .Distinct()
                    .Where(numero => !listasExistentes.Any(e => e.numero == numero))
                    .Select(numero => new ListaPrecio
                    {
                        numero = numero,
                        descripcion = $"Lista {numero}"
                    })
                    .ToList();


                if (nuevasListas.Any())
                {
                    await _context.ListaPrecio.AddRangeAsync(nuevasListas);
                    await _context.SaveChangesAsync();
                }

                // 🔹 3. Actualizar la lista de listas existentes (por si se agregaron nuevas)
                listasExistentes = await _context.ListaPrecio
                    .Select(lp => new { lp.numero, lp.id })
                    .ToListAsync();

                // 🔹 4. Obtener todos los productos existentes
                var productos = await _context.Producto
                    .Select(p => new { p.id, p.code })
                    .ToListAsync();

                // 🔹 5. Obtener detalles existentes para evitar duplicados
                var detallesExistentes = await _context.ListaPrecioDetalle
                    .Select(d => new { d.listaPrecioNumero, d.productoId })
                    .ToListAsync();

                var nuevosDetalles = new List<ListaPrecioDetalle>();

                // 🔹 6. Recorrer cada producto con sus precios
                foreach (var item in listaPrecioSAP)
                {
                    var producto = productos.FirstOrDefault(p => p.code == item.ItemCode);
                    if (producto == null)
                        continue; // puedes registrar el producto si quieres, pero lo omitimos por ahora

                    foreach (var precio in item.ItemPrices)
                    {
                        if (precio.PriceList == null || precio.Price == null)
                            continue;

                        int listaNumero = precio.PriceList.Value;
                        decimal precioValor = precio.Price.Value;

                        var lista = listasExistentes.FirstOrDefault(l => l.numero == listaNumero);
                        if (lista == null)
                            continue;

                        // Evitar duplicados
                        bool existe = detallesExistentes.Any(d =>
                            d.listaPrecioNumero == listaNumero && d.productoId == producto.id);

                        if (existe)
                            continue;

                        nuevosDetalles.Add(new ListaPrecioDetalle
                        {
                            listaPrecioId = lista.id,
                            listaPrecioNumero = listaNumero,
                            productoId = producto.id,
                            precio = precioValor * 1.18m,
                            empaque = 1,
                            bulto = 1
                        });
                    }
                }

                // 🔹 7. Insertar los nuevos detalles
                if (nuevosDetalles.Any())
                {
                    await _context.ListaPrecioDetalle.AddRangeAsync(nuevosDetalles);
                    await _context.SaveChangesAsync();
                }

                return new
                {
                    exito = true,
                    listasAgregadas = nuevasListas.Count,
                    detallesAgregados = nuevosDetalles.Count
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar lista de precios SAP: {ex.Message}");
                return new { exito = false, mensaje = ex.Message };
            }
        }

    }
}
