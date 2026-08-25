using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.Data.Context;
using AppVentasAPI.DTOs.Producto.Response;
using AppVentasAPI.Entities;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace AppVentasAPI.Services
{
    public class ProductoService : IProductoService
    {
        private readonly CoreDBContext _context;

        public ProductoService(CoreDBContext context)
        {
            _context = context;
        }

        public async Task<object> RegistrarListaSAPAsync(List<ProductoSAP> productosSAP)
        {
            try
            {
                // 🔹 Obtener los códigos de productos que ya existen en la BD
                var codigosExistentes = await _context.Producto
                    .Select(c => c.code)
                    .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevosProductos = productosSAP
                    .Where(c => !codigosExistentes.Contains(c.ItemCode))
                    .Select(c => new Producto
                    {
                        code = c.ItemCode,
                        nombre = c.ItemName,
                        imagen = "",
                        generico = "",
                        descripcionGenerico = "",
                        descripcionColores = "",
                        surtido = false,
                        activoVenta = c.SalesItem,
                        tipoPaquete = "",
                        familia = "",
                        subFamilia = ""
                    })
                    .ToList();

                if (nuevosProductos.Any())
                {
                    await _context.Producto.AddRangeAsync(nuevosProductos);
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar productos SAP: {ex.Message}");
                return false;
            }
        }

        public async Task<List<ProductoListadoOSIS>> ListarProductos(string RUC)
        {
            var param = new SqlParameter("@RUC", RUC);

            var data = await _context.ProductoListadoOSIS
                .FromSqlRaw("EXEC CLOUD.MASTERLOGIC.ProductoListaPrecioAppVentas @RUC", param)
                .AsNoTracking()
                .ToListAsync();

            var codigosSinDistribucion = new HashSet<string>(
                await _context.ProductosSinDistribucionEmpaqueAppVenta
                    .AsNoTracking()
                    .Where(producto => producto.Activo)
                    .Select(producto => producto.Codigo)
                    .ToListAsync(),
                StringComparer.OrdinalIgnoreCase);

            foreach (var producto in data)
            {
                producto.PermiteDistribucionEmpaque =
                    !codigosSinDistribucion.Contains(producto.CodOrigen);
            }

            return data;
                


            //var lista = await _context.ProductoAppVentas
            //    .Where(p => p.Tipo == "PT")
            //    .Select(p => new ProductoListadoDTO
            //    {
            //        CodOrigen = p.Cod_origen,
            //        DescProductoOrigen = p.Desc_producto_Origen,
            //        DescSapCodigoOrigen = p.Descripcion_sap_codigo_origen
            //    })
            //    .Distinct().ToListAsync();

            //return lista;
        }

        public async Task<bool> PermiteDistribucionEmpaque(string codigoProducto)
        {
            string codigo = codigoProducto?.Trim() ?? string.Empty;
            if (codigo.Length == 0) return true;

            bool excluido = await _context.ProductosSinDistribucionEmpaqueAppVenta
                .AsNoTracking()
                .AnyAsync(producto => producto.Activo && producto.Codigo == codigo);

            return !excluido;
        }

        public async Task<List<ColoresListadoProductoDTO>> ListarColoresProducto(string codigoProducto)
        {
            var lista = await _context.ProductoAppVentas
                .Where(p => p.Cod_origen == codigoProducto)
                .Select(p => new ColoresListadoProductoDTO
                {
                    Id = p.Id,
                    CodColor = p.Cod_color,
                    DescColorLimpio = p.Desc_color_limpio,
                    DescripcionSapColor = p.Descripcion_sap_color,
                    CodigoSapFinal = p.Codigo_sap_final,
                    ImagenUrl = p.Imagen_url,
                    Surtido = _context.ProductosSurtidosAppVenta
                        .Any(s => s.codigo == p.Cod_origen && s.activo)
                })
                .Distinct().ToListAsync();

            return lista;
        }

        public async Task<byte[]> ObtenerImagen(string codigo)
        {
            var param = new SqlParameter("@codigo", codigo);

            var resultado = await _context.ImagenDTO
                .FromSqlRaw("EXEC CLOUD.MASTERLOGIC.ImagenProducto @codigo", param)
                .AsNoTracking()
                .ToListAsync();

            return resultado.FirstOrDefault()?.FileStream;
        }

        public async Task<ImportacionProductosResultadoDTO> ImportarProductosExcelAsync(
            Stream archivo,
            CancellationToken cancellationToken = default)
        {
            DataTable productos = LeerProductosExcel(
                archivo,
                out int filasLeidas,
                out int filasVaciasIgnoradas);

            var connection = (SqlConnection)_context.Database.GetDbConnection();
            bool cerrarConexion = connection.State != ConnectionState.Open;

            if (cerrarConexion)
                await connection.OpenAsync(cancellationToken);

            try
            {
                await using var transaction =
                    (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

                try
                {
                    using var bulkCopy = new SqlBulkCopy(
                        connection,
                        SqlBulkCopyOptions.TableLock | SqlBulkCopyOptions.CheckConstraints,
                        transaction)
                    {
                        DestinationTableName = "[MASTERLOGIC].[ProductoAppVentasNueva]",
                        BatchSize = 1000,
                        BulkCopyTimeout = 120
                    };

                    foreach (DataColumn column in productos.Columns)
                        bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);

                    await bulkCopy.WriteToServerAsync(productos, cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                }
                catch
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    throw;
                }
            }
            finally
            {
                if (cerrarConexion)
                    await connection.CloseAsync();
            }

            return new ImportacionProductosResultadoDTO
            {
                FilasLeidas = filasLeidas,
                FilasInsertadas = productos.Rows.Count,
                FilasVaciasIgnoradas = filasVaciasIgnoradas
            };
        }

        private static DataTable LeerProductosExcel(
            Stream archivo,
            out int filasLeidas,
            out int filasVaciasIgnoradas)
        {
            try
            {
                using var workbook = new XLWorkbook(archivo);
                var worksheet = workbook.Worksheets.FirstOrDefault()
                    ?? throw new InvalidDataException("El Excel no contiene ninguna hoja.");
                var headerRow = worksheet.FirstRowUsed()
                    ?? throw new InvalidDataException("El Excel está vacío.");

                var expectedColumns = new Dictionary<string, string>
                {
                    ["TIPO"] = "Tipo",
                    ["CODORIGEN"] = "Cod_origen",
                    ["DESCRIPCIONPRODUCTOORIGEN"] = "Desc_producto_origen",
                    ["CODCOLOR"] = "Cod_color",
                    ["DESCRIPCIONCOLORLIMPIO"] = "Desc_color_limpio",
                    ["DESCRIPCIONSAP"] = "Descripcion_sap_codigo_origen",
                    ["PRODUCTOCCOLOR"] = "Descripcion_sap_color",
                    ["CODIGOSAPFINAL"] = "Codigo_sap_final"
                };

                var columnPositions = new Dictionary<string, int>();
                foreach (var cell in headerRow.CellsUsed())
                {
                    string normalizedHeader = NormalizarEncabezado(cell.GetFormattedString());
                    if (expectedColumns.TryGetValue(normalizedHeader, out string? destinationColumn))
                        columnPositions[destinationColumn] = cell.Address.ColumnNumber;
                }

                var missingColumns = expectedColumns.Values
                    .Where(column => !columnPositions.ContainsKey(column))
                    .ToList();

                if (missingColumns.Count > 0)
                {
                    throw new InvalidDataException(
                        $"Faltan columnas requeridas en el Excel: {string.Join(", ", missingColumns)}.");
                }

                var table = CrearTablaProductos();
                var validationErrors = new List<string>();
                int lastRowNumber = worksheet.LastRowUsed()?.RowNumber() ?? headerRow.RowNumber();
                filasLeidas = Math.Max(0, lastRowNumber - headerRow.RowNumber());
                filasVaciasIgnoradas = 0;

                for (int rowNumber = headerRow.RowNumber() + 1; rowNumber <= lastRowNumber; rowNumber++)
                {
                    var values = columnPositions.ToDictionary(
                        pair => pair.Key,
                        pair => TextoCelda(worksheet.Cell(rowNumber, pair.Value)));

                    if (values.Values.All(string.IsNullOrWhiteSpace))
                    {
                        filasVaciasIgnoradas++;
                        continue;
                    }

                    ValidarLongitud(values, "Tipo", 100, rowNumber, validationErrors);
                    ValidarLongitud(values, "Cod_origen", 100, rowNumber, validationErrors);
                    ValidarLongitud(values, "Desc_producto_origen", 300, rowNumber, validationErrors);
                    ValidarLongitud(values, "Cod_color", 100, rowNumber, validationErrors);
                    ValidarLongitud(values, "Desc_color_limpio", 300, rowNumber, validationErrors);
                    ValidarLongitud(values, "Descripcion_sap_codigo_origen", 300, rowNumber, validationErrors);
                    ValidarLongitud(values, "Descripcion_sap_color", 300, rowNumber, validationErrors);
                    ValidarLongitud(values, "Codigo_sap_final", 100, rowNumber, validationErrors);

                    table.Rows.Add(
                        ValorBaseDatos(values["Tipo"]),
                        ValorBaseDatos(values["Cod_origen"]),
                        ValorBaseDatos(values["Desc_producto_origen"]),
                        ValorBaseDatos(values["Cod_color"]),
                        ValorBaseDatos(values["Desc_color_limpio"]),
                        ValorBaseDatos(values["Descripcion_sap_codigo_origen"]),
                        ValorBaseDatos(values["Descripcion_sap_color"]),
                        ValorBaseDatos(values["Codigo_sap_final"]),
                        DBNull.Value);
                }

                if (validationErrors.Count > 0)
                {
                    throw new InvalidDataException(
                        "El Excel contiene valores que exceden el tamaño permitido: " +
                        string.Join(" ", validationErrors.Take(10)) +
                        (validationErrors.Count > 10 ? $" Hay {validationErrors.Count - 10} errores adicionales." : ""));
                }

                if (table.Rows.Count == 0)
                    throw new InvalidDataException("El Excel no contiene filas de productos.");

                return table;
            }
            catch (InvalidDataException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new InvalidDataException(
                    "No se pudo leer el archivo. Verifique que sea un Excel .xlsx válido.",
                    exception);
            }
        }

        private static DataTable CrearTablaProductos()
        {
            var table = new DataTable();
            table.Columns.Add("Tipo", typeof(string));
            table.Columns.Add("Cod_origen", typeof(string));
            table.Columns.Add("Desc_producto_origen", typeof(string));
            table.Columns.Add("Cod_color", typeof(string));
            table.Columns.Add("Desc_color_limpio", typeof(string));
            table.Columns.Add("Descripcion_sap_codigo_origen", typeof(string));
            table.Columns.Add("Descripcion_sap_color", typeof(string));
            table.Columns.Add("Codigo_sap_final", typeof(string));
            table.Columns.Add("Imagen_url", typeof(string));
            return table;
        }

        private static string? TextoCelda(IXLCell cell)
        {
            string value = cell.GetFormattedString().Trim();
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private static object ValorBaseDatos(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;

        private static void ValidarLongitud(
            IReadOnlyDictionary<string, string?> values,
            string column,
            int maximumLength,
            int rowNumber,
            ICollection<string> errors)
        {
            string? value = values[column];
            if (value?.Length > maximumLength)
            {
                errors.Add(
                    $"Fila {rowNumber}, columna {column}: {value.Length}/{maximumLength} caracteres.");
            }
        }

        private static string NormalizarEncabezado(string value)
        {
            string decomposed = value.Trim().Normalize(NormalizationForm.FormD);
            var result = new StringBuilder(decomposed.Length);

            foreach (char character in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                    continue;

                if (char.IsLetterOrDigit(character))
                    result.Append(char.ToUpperInvariant(character));
            }

            return result.ToString();
        }

        public async Task<List<ProductoVendedorOSIS>> ObtenerProductosSP(string vendedor)
        {
            var codigoVendedor = await _context.CodigoVendedor.Where(p => p.nombreVendedor == vendedor).Select(p => p.codigoVendedor).FirstOrDefaultAsync();

            var param = new SqlParameter("@VendedorCodigo", codigoVendedor);

            var data = await _context.ProductosVendedorOSIS
                .FromSqlRaw("EXEC CLOUD.dbo.usp_ObtenerProductosPorVendedor @VendedorCodigo", param)
                .ToListAsync();

            return data;
        }

        public async Task<object> Productos(string NombreVendedor)
        {
            // obtenemos los datos del SP
            var productosPlano = await ObtenerProductosSP(NombreVendedor);

            // agrupamos igual que antes
            var productos = productosPlano
                .GroupBy(p => new
                {
                    p.code,
                    p.nombre,
                    p.imagen,
                    p.integrador,
                    p.empaque,
                    p.bulto,
                    p.descripcion,
                    p.descripcionIntegrador,
                    p.surtido
                })
                .Select(g => new
                {
                    id = g.Key.code.Trim(),  // NO VIENE DEL SP, si quieres puedo agregarlo
                    code = g.Key.code.Trim(),
                    nombre = g.Key.nombre.Trim(),
                    imagen = g.Key.imagen,
                    integrador = g.Key.integrador.Trim(),
                    empaque = g.Key.empaque,
                    bulto = g.Key.bulto,
                    descripcion = g.Key.descripcion.Trim(),
                    descripcionIntegrador = g.Key.descripcionIntegrador.Trim(),
                    surtido = g.Key.surtido,
                    listaPrecios = g.Select(x => new
                    {
                        listaPrecio = x.listaPrecio,
                        precio = x.precio
                    }).Distinct().ToList()
                })
                .ToList();

            return new { productosPlano };
        }


        //public async Task<ActionResult<object>> Productos(string NombreVendedor)
        //{


        //    var productosPlano = await (
        //        from pro in _context.Producto
        //        join listdet in _context.ListaPrecioDetalle on pro.id equals listdet.productoId
        //        join lista in _context.ListaPrecio on listdet.listaPrecioId equals lista.id   
        //        join cli in _context.Cliente on lista.numero equals cli.numeroListaPrecio     
        //        join ven in _context.Vendedor on cli.vendedorId equals ven.id
        //        where ven.usuario == NombreVendedor && pro.activoVenta == "tYes"
        //        select new
        //        {
        //            id = pro.id,
        //            code = pro.code,
        //            nombre = pro.nombre,
        //            imagen = pro.imagen,
        //            integrador = pro.generico,
        //            empaque = listdet.empaque,
        //            bulto = listdet.bulto,
        //            descripcion = pro.descripcionColores,
        //            descripcionIntegrador = pro.descripcionGenerico,
        //            surtido = pro.surtido,
        //            listaPrecio = lista.numero,
        //            precio = listdet.precio
        //        }
        //    ).ToListAsync();

        //    var productos = productosPlano
        //        .GroupBy(p => new
        //        {
        //            p.id,
        //            p.code,
        //            p.nombre,
        //            p.imagen,
        //            p.integrador,
        //            p.empaque,
        //            p.bulto,
        //            p.descripcion,
        //            p.descripcionIntegrador,
        //            p.surtido
        //        })
        //        .Select(g => new
        //        {
        //            id = g.Key.id,
        //            code = g.Key.code,
        //            nombre = g.Key.nombre,
        //            imagen = g.Key.imagen,
        //            integrador = g.Key.integrador,
        //            empaque = g.Key.empaque,
        //            bulto = g.Key.bulto,
        //            descripcion = g.Key.descripcion,
        //            descripcionIntegrador = g.Key.descripcionIntegrador,
        //            surtido = g.Key.surtido,
        //            listaPrecios = g.Select(x => new
        //            {
        //                listaPrecio = x.listaPrecio,
        //                precio = x.precio
        //            }).Distinct().ToList()
        //        })
        //        .ToList();

        //    return new { productos };
        //}

        public async Task<ActionResult<object>> ProductoXPaquete(string nombreVendedor)
        {
            var productos = await _context.ProductoXPaquetes
                .Where(p => p.Paquete.cliente.vendedor.usuario == nombreVendedor)
                .GroupBy(p => p.paqueteId)
                .Select(g => new
                {
                    paqueteId = g.Key,
                    productos = g.Select(x => new
                    {
                        productoId = x.productoId
                    }).ToList()
                })
                .ToListAsync();

            return productos;

        } 



    }
}
