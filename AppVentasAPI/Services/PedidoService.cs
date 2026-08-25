using AppVentasAPI.Integrations.SAP;
using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.Data.Context;
using AppVentasAPI.Entities;
using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using AppVentasAPI.DTOs.Pedido.Request;
using System.Net.Mail;
using System.Net;
using B1SLayer;
using System.Drawing.Printing;
using System.Xml.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using AppVentasAPI.Integrations.OSIS.DTOs;
using Microsoft.Data.SqlClient;
using AppVentasAPI.DTOs.Pedido.Response;

namespace AppVentasAPI.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly CoreDBContext _context;
        private readonly XimesaAppDbContext _contextPrueba;
        public readonly SAPCaller _sapCaller;
        private readonly SLConnection _sl;
        private readonly IEmailService _emailService;


        public PedidoService(CoreDBContext context, XimesaAppDbContext contextPrueba, SAPCaller sapCaller, IEmailService emailService)
        {
            _context = context;
            _contextPrueba = contextPrueba;
            _sapCaller = sapCaller;
            _sl = new SLConnection(UtilsSAP.URL_SAP_PRU, UtilsSAP.BD_SAP_DEV, UtilsSAP.UserSAP, UtilsSAP.PassSAP);


            _emailService = emailService;


        }

        public async Task<object> RegistrarListaSAPAsync(List<PedidoSAP> pedidosSAP)
        {
            try
            {

                // 🔹 Obtener los códigos de pedidos que ya existen en la BD
                var codigosExistentes = await _context.Pedido
                    .Select(c => c.numPedido)
                    .ToListAsync();

                // 🔹 Filtrar solo los nuevos
                var nuevosPedidos = pedidosSAP
                    .Where(c => !codigosExistentes.Contains(c.DocNum.ToString()))
                    .Select(c => new Pedido
                    {
                        numPedido = c.DocNum.ToString(),
                        decision = "",
                        cliente = c.CardCode,
                        items = 0,
                        monto = c.DocTotal,
                        avance = 0,
                        situacion = c.DocumentStatus,
                        FechaRegistro = c.DocDate
                    })
                    .ToList();

                if (nuevosPedidos.Any())
                {
                    await _context.Pedido.AddRangeAsync(nuevosPedidos);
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

        public async Task<List<PedidosVendedorOSIS>> ObtenerPedidosSP(string vendedor)
        {
            var codigoVendedor = await _context.CodigoVendedor.Where(p => p.nombreVendedor == vendedor). Select(p => p.codigoVendedor).FirstOrDefaultAsync();

            var param = new SqlParameter("@VendedorCodigo", codigoVendedor);

            var data = await _context.PedidosVendedorOSIS
                .FromSqlRaw("EXEC CLOUD.dbo.usp_ObtenerPedidosVendedor @VendedorCodigo", param)
                .ToListAsync();

            return data;
        }

        public async Task<List<PedidosVendedorOSIS>> ObtenerPedidosClienteSP(string ruc)
        {
            var param = new SqlParameter("@RUC", ruc);

            var data = await _context.PedidosVendedorOSIS
                .FromSqlRaw("EXEC CLOUD.dbo.usp_ObtenerPedidosCliente @RUC", param)
                .ToListAsync();

            return data;
        }

        public async Task<ActionResult<object>> ClientesConPedidos(string NombreVendedor)
        {
            var pedidos = await ObtenerPedidosSP(NombreVendedor);

            var resumenClientes = pedidos
                .GroupBy(x => new { x.cliente, x.ruc })
                .Select(g => new
                {
                    cliente = g.Key.cliente,
                    ruc = g.Key.ruc,
                    cantidadPedidos = g.Count(),
                    totalItems = g.Sum(x => x.items),
                    totalMonto = g.Sum(x => x.monto),
                    totalAvance = Math.Round(g.Sum(x => x.avance) / g.Count(), 2)
                })
                .OrderByDescending(x => x.cantidadPedidos)
                .ToList();

            return resumenClientes;
        }

        public async Task<ActionResult<object>> PedidosCliente(string ruc)
        {
            var pedidos = await ObtenerPedidosClienteSP(ruc);

            return pedidos;
        }

        public async Task<ActionResult<object>> TotalPedidosVendedor(string NombreVendedor)
        {
            var pedidos = await ObtenerPedidosSP(NombreVendedor);

            int pedidosactivos = pedidos.Count;
            int pedidospendientes = pedidos.Count(x => x.estado == "0");
            int pedidosautorizados = pedidos.Count(x => x.estado == "1");
            int pedidosrechazados = pedidos.Count(x => x.estado == "2");

            return new
            {
                pedidospendientes,
                pedidosautorizados,
                pedidosrechazados,
                pedidos
            };
        }

        public async Task<ActionResult<object>> PedidosVendedor(string NombreVendedor)
        {

            //DateTime fecha = DateTime.UtcNow.AddHours(-5);

            //var pedidos = await (
            //        from cli in _context.Cliente
            //        join ped in _context.Pedido on cli.code equals ped.cliente
            //        join ven in _context.Vendedor on cli.vendedorId equals ven.id
            //        where ven.usuario == NombreVendedor && ped.estado != 0
            //        select new
            //        {   identificador = ped.id,
            //            id = ped.numPedido ?? "PEND",
            //            estado = ped.estado,
            //            cliente = cli.nombre,
            //            ped.items,
            //            ped.monto,
            //            ped.avance,
            //            cerrado = ped.situacion == "bost_Close" ? true : false,
            //            ped.FechaRegistro
            //        }
            //    ).OrderByDescending(p => p.FechaRegistro).ToListAsync();

            var pedidos = await ObtenerPedidosSP(NombreVendedor);

            // 📌 Conteos SIN limitar
            int pedidosactivos = pedidos.Count;
            int pedidospendientes = pedidos.Count(x => x.estado == "0");
            int pedidosautorizados = pedidos.Count(x => x.estado == "1");
            int pedidosrechazados = pedidos.Count(x => x.estado == "2");

            // 📌 Solo los 10 últimos pedidos (ordenados por fecha)
            var ultimosPedidos = pedidos
                .OrderByDescending(x => x.fechaRegistro)
                .Take(10)
                .ToList();

            // 📌 Armar la respuesta final
            return new
            {
                pedidospendientes,
                pedidosautorizados,
                pedidosrechazados,
                pedidos = ultimosPedidos
            };

        }

        public async Task<int> GuardarPrePedido(PrePedidoRegistroOSIS request)
        {
            var prePedido = new PrePedido
            {
                RUC = request.RUC,
                NombreCliente = request.NombreCliente,
                DireccionEntrega = request.DireccionEntrega,
                CondicionPago = request.CondicionPago,
                DescripcionCondicionPago = request.DescripcionCondicionPago,
                TipoListaPrecioCodigo = request.TipoListaPrecioCodigo,
                TipoListaPrecioDescripcion = request.TipoListaPrecioDescripcion,
                Observacion = request.Observacion,
                CorreoOpcional = request.CorreoOpcional,
                DireccionEntregaOpcional = request.DireccionEntregaOpcional,
                RecojoInmediato = request.RecojoInmediato,
                CodigoVendedor = request.CodigoVendedor,
                FechaCreacion = DateTime.UtcNow.AddHours(-5),
                Estado = "BORRADOR"
            };

            _context.PrePedido.Add(prePedido);
            await _context.SaveChangesAsync();

            var detalles = request.Productos.Select(p => new PrePedidoDetalle
            {
                PrePedidoId = prePedido.id,
                ProductoId = p.ProductoId,
                Color = p.Color,
                Cantidad = p.Cantidad,
                ObservacionProducto = p.ObservacionProducto,
                DescripcionProducto = p.DescripcionProducto,
                CodigoSap = p.CodigoSap,
                Precio = p.Precio,
                CantidadEmpaque = p.CantidadEmpaque,
                CantidadBulto = p.CantidadBulto,
                DistribucionEmpaque = p.DistribucionEmpaque,
                CantidadEmpaquesDistribucion = p.CantidadEmpaquesDistribucion
            }).ToList();

            _context.PrePedidoDetalle.AddRange(detalles);
            await _context.SaveChangesAsync();

            return prePedido.id;
        }

        public async Task<int> GuardarPrePedidoPdf(PrePedidoRegistroOSIS request, byte[] pdfBytes, string pdfFileName)
        {
            var prePedido = new PrePedido
            {
                RUC = request.RUC,
                NombreCliente = request.NombreCliente,
                DireccionEntrega = request.DireccionEntrega,
                CondicionPago = request.CondicionPago,
                DescripcionCondicionPago = request.DescripcionCondicionPago,
                TipoListaPrecioCodigo = request.TipoListaPrecioCodigo,
                TipoListaPrecioDescripcion = request.TipoListaPrecioDescripcion,
                Observacion = request.Observacion,
                CorreoOpcional = request.CorreoOpcional,
                DireccionEntregaOpcional = request.DireccionEntregaOpcional,
                RecojoInmediato = request.RecojoInmediato,
                CodigoVendedor = request.CodigoVendedor,
                FechaCreacion = DateTime.UtcNow.AddHours(-5),
                Estado = "BORRADOR"
            };

            _context.PrePedido.Add(prePedido);
            await _context.SaveChangesAsync();

            var detalles = request.Productos.Select(p => new PrePedidoDetalle
            {
                PrePedidoId = prePedido.id,
                ProductoId = p.ProductoId,
                Color = p.Color,
                Cantidad = p.Cantidad,
                ObservacionProducto = p.ObservacionProducto,
                DescripcionProducto = p.DescripcionProducto,
                CodigoSap = p.CodigoSap,
                Precio = p.Precio,
                CantidadEmpaque = p.CantidadEmpaque,
                CantidadBulto = p.CantidadBulto,
                DistribucionEmpaque = p.DistribucionEmpaque,
                CantidadEmpaquesDistribucion = p.CantidadEmpaquesDistribucion
            }).ToList();

            _context.PrePedidoDetalle.AddRange(detalles);
            await _context.SaveChangesAsync();

            return prePedido.id;
        }

        public async Task EnviarPdfPrePedido(int prePedidoId, PrePedidoRegistroOSIS request, byte[] pdfBytes)
        {
            bool existe = await _context.PrePedido.AnyAsync(prePedido => prePedido.id == prePedidoId);
            if (!existe)
                throw new InvalidOperationException($"No existe el prepedido #{prePedidoId}.");

            // Regla funcional: crear o actualizar un PrePedido nunca envía correo.
        }

        public Task EnviarPdfPrePedido(string codigoPrePedido, PrePedidoRegistroOSIS request, byte[] pdfBytes)
        {
            if (string.IsNullOrWhiteSpace(codigoPrePedido))
                throw new ArgumentException("CodigoPrePedido es obligatorio para enviar el correo.");

            return Task.CompletedTask;
        }

        public Task EnviarPdfPedido(
            PrePedidoRegistroOSIS request,
            byte[] pdfBytes,
            string? numeroPedido = null)
        {
            EnviarCorreoPdf(request, pdfBytes, "Pedido", numeroPedido, "pedido");
            return Task.CompletedTask;
        }

        private void EnviarCorreoPdf(
            PrePedidoRegistroOSIS request,
            byte[] pdfBytes,
            string tipoDocumento,
            string? numeroDocumento,
            string prefijoArchivo)
        {
            var destinatarios = new[] { request.CorreoVendedor, request.CorreoOpcional }
                .Where(correo => !string.IsNullOrWhiteSpace(correo))
                .Select(correo => correo!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!destinatarios.Any()) return;

            string numero = string.IsNullOrWhiteSpace(numeroDocumento)
                ? ""
                : $" N.° {LimpiarTextoAsunto(numeroDocumento)}";
            string documento = $"{tipoDocumento}{numero}";
            string nombreCliente = LimpiarTextoAsunto(request.NombreCliente);
            string asunto = string.IsNullOrWhiteSpace(nombreCliente)
                ? documento
                : $"{nombreCliente} - {documento}";
            string fileName = string.IsNullOrWhiteSpace(numeroDocumento)
                ? $"{prefijoArchivo}.pdf"
                : $"{prefijoArchivo}-{numeroDocumento}.pdf";

            _emailService.EnviarCorreoPdf(
                string.Join(";", destinatarios),
                "",
                "",
                asunto,
                ConstruirCuerpoCorreo(request, tipoDocumento, numero),
                pdfBytes,
                fileName);
        }

        private static string LimpiarTextoAsunto(string? valor)
        {
            return (valor ?? string.Empty)
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Trim();
        }

        private static string ConstruirCuerpoCorreo(
            PrePedidoRegistroOSIS request,
            string tipoDocumento,
            string numero)
        {
            var productos = request.Productos ?? new List<PrePedidoProducto>();
            decimal cantidadTotal = productos.Sum(producto => producto.Cantidad);
            decimal total = productos.Sum(producto => producto.Cantidad * producto.Precio);
            string? canal = string.IsNullOrWhiteSpace(request.TipoListaPrecioDescripcion)
                ? request.TipoListaPrecioCodigo
                : request.TipoListaPrecioDescripcion;

            return $@"
                <div style='font-family:Arial,sans-serif;color:#202733;max-width:760px'>
                  <h2 style='color:#123458;margin-bottom:4px'>{Html(tipoDocumento)}{(string.IsNullOrWhiteSpace(numero) ? "" : Html(numero))}</h2>
                  <p style='margin-top:0'>Se adjunta el documento generado para el siguiente cliente.</p>
                  <table style='border-collapse:collapse;margin-bottom:18px'>
                    <tr><td style='padding:4px 12px 4px 0'><strong>Cliente:</strong></td><td>{Html(request.NombreCliente)}</td></tr>
                    <tr><td style='padding:4px 12px 4px 0'><strong>RUC:</strong></td><td>{Html(request.RUC)}</td></tr>
                    <tr><td style='padding:4px 12px 4px 0'><strong>Dirección:</strong></td><td>{Html(request.DireccionEntrega)}</td></tr>
                    <tr><td style='padding:4px 12px 4px 0'><strong>Condición de pago:</strong></td><td>{Html(request.DescripcionCondicionPago)}</td></tr>
                    <tr><td style='padding:4px 12px 4px 0'><strong>Canal:</strong></td><td>{Html(canal)}</td></tr>
                    <tr><td style='padding:4px 12px 4px 0'><strong>Recojo inmediato:</strong></td><td>{(request.RecojoInmediato ? "Sí" : "No")}</td></tr>
                  </table>
                  <div style='background:#f4f7fb;border:1px solid #d8dee8;padding:14px;margin-bottom:16px'>
                    <h3 style='color:#123458;margin:0 0 10px'>Resumen</h3>
                    <p style='margin:5px 0'><strong>Productos:</strong> {productos.Count}</p>
                    <p style='margin:5px 0'><strong>Cantidad total:</strong> {cantidadTotal:N2}</p>
                    <p style='margin:5px 0'><strong>Precio total (con IGV):</strong> S/ {total:N3}</p>
                  </div>
                  <p style='font-size:12px;color:#667085'>Precios y stock referenciales, sujetos a validación.</p>
                </div>";
        }

        private static string Html(string? value)
        {
            return WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(value) ? "-" : value.Trim());
        }

        public async Task<List<PrePedidoListadoDTO>> ListarPrePedido(string codigoVendedor)
        {
            var fechaHoy = DateTime.UtcNow.AddHours(-5).Date;

            var lista = await _context.PrePedido
                .Where(p => p.CodigoVendedor == codigoVendedor && p.Estado == "BORRADOR")
                .Select(p => new PrePedidoListadoDTO
                {
                    Id = p.id,
                    RUC = p.RUC,
                    Cliente = p.NombreCliente,
                    FechaCreacion = p.FechaCreacion,
                    CantidadProductos = _context.PrePedidoDetalle
                        .Count(d => d.PrePedidoId == p.id),
                    Estado = p.Estado,
                    RecojoInmediato = p.RecojoInmediato
                })
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();

            return lista;
        }

        public async Task<PrePedidoDetalleDTO> ObtenerDetallePrePedido(int id)
        {
            var prePedido = await _context.PrePedido
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.id == id);

            if (prePedido == null)
                return null;

            var resultado = new PrePedidoDetalleDTO
            {
                Id = prePedido.id,
                RUC = prePedido.RUC,
                NombreCliente = prePedido.NombreCliente,
                DireccionEntrega = prePedido.DireccionEntrega,
                DescripcionCondicionPago = prePedido.DescripcionCondicionPago,
                TipoListaPrecioCodigo = prePedido.TipoListaPrecioCodigo,
                TipoListaPrecioDescripcion = prePedido.TipoListaPrecioDescripcion,
                DireccionEntregaOpcional = prePedido.DireccionEntregaOpcional,
                CorreoOpcional = prePedido.CorreoOpcional,
                RecojoInmediato = prePedido.RecojoInmediato,
                CondicionPago = prePedido.CondicionPago,
                Observacion = prePedido.Observacion,
                Productos = prePedido.Detalles.Select(d => new PrePedidoProductoDTO
                {
                    ProductoId = d.ProductoId,
                    Color = d.Color,
                    Cantidad = d.Cantidad,
                    ObservacionProducto = d.ObservacionProducto,
                    DescripcionProducto = d.DescripcionProducto,
                    CodigoSap = d.CodigoSap,
                    Precio = d.Precio,
                    CantidadEmpaque = d.CantidadEmpaque,
                    CantidadBulto = d.CantidadBulto,
                    DistribucionEmpaque = d.DistribucionEmpaque,
                    CantidadEmpaquesDistribucion = d.CantidadEmpaquesDistribucion
                }).ToList()
            };

            return resultado;
        }

        public async Task<bool> MarcarPrePedidoComoTrabajado(int id)
        {
            var prePedido = await _context.PrePedido
                .FirstOrDefaultAsync(p => p.id == id);

            if (prePedido == null)
                return false;

            prePedido.Estado = "TRABAJADO";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<object> GenerarPedidoAsyncSP(PedidoRegistroOSIS request, string codigoVendedor)
        {
            try
            {
                var productosAgrupados = request.Productos
                    .GroupBy(p => p.PRD_CODPRD)
                    .Select(g => new
                    {
                        PRD_CODPRD = g.Key,
                        PRD_CANSOL = g.Sum(x => x.PRD_CANSOL),
                        OBSERVACION_PRODUCTO = g.First().OBSERVACION_PRODUCTO
                    })
                    .ToList();

                var jsonProductos = JsonConvert.SerializeObject(productosAgrupados);

                var precios = await _context.Set<PrecioProducto>()
                    .FromSqlRaw(
                        @"EXEC CLOUD.dbo.usp_ObtenerPreciosProductosCliente 
                  @Cliente, @productos",
                        new SqlParameter("@Cliente", request.AUX_CODAUX),
                        new SqlParameter("@productos", jsonProductos)
                    )
                    .AsNoTracking()
                    .ToListAsync();

                if (!precios.Any())
                {
                    return new BadRequestObjectResult(new
                    {
                        mensaje = "No se encontraron precios para los productos"
                    });
                }

                var productosSinPrecio = request.Productos
                    .Where(p => !precios.Any(pr => pr.PRD_CODPRD == p.PRD_CODPRD))
                    .ToList();

                if (productosSinPrecio.Any())
                {
                    return new BadRequestObjectResult(new
                    {
                        mensaje = "Existen productos sin precio",
                        productos = productosSinPrecio.Select(p => p.PRD_CODPRD)
                    });
                }

                var jsonProductosPrecio = JsonConvert.SerializeObject(precios);

                var observacion = request.PPC_OBSPED?.Trim() ?? string.Empty;
                var direccionEntregaOpcional = request.DireccionEntregaOpcional?.Trim() ?? string.Empty;
                var observacionPedido = string.IsNullOrEmpty(direccionEntregaOpcional)
                    ? observacion
                    : string.IsNullOrEmpty(observacion)
                        ? direccionEntregaOpcional
                        : $"{observacion} / {direccionEntregaOpcional}";

                var result = await _context.Set<ResultadoPedido>()
                    .FromSqlRaw(
                        @"EXEC MASTERLOGIC.GenerarPedidoAppVentas 
                        @AUX_CODAUX, @CPA_CODCPA, @PPC_OBSPED, @VDE_CODVDE, @productos, @PPC_FLGENT",
                        new SqlParameter("@AUX_CODAUX", request.AUX_CODAUX),
                        new SqlParameter("@CPA_CODCPA", request.CPA_CODCPA),
                        new SqlParameter("@PPC_OBSPED", observacionPedido),
                        new SqlParameter("@VDE_CODVDE", codigoVendedor),
                        new SqlParameter("@productos", jsonProductosPrecio),
                        new SqlParameter("@PPC_FLGENT", request.PPC_FLGENT == 1 ? 1 : 0)
                    )
                    .AsNoTracking()
                    .ToListAsync();

                return result.FirstOrDefault();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return new
                {
                    mensaje = "Error al generar pedido",
                    detalle = ex.Message
                };
            }
        }


        public async Task<object> GenerarPedidoAsync(string nombreVendedor, PedidoRegistro request, string user, string password)
        {
            try
            {
                var loginSap = _sapCaller.ConexionSAP("", "", "", 0);
                if (loginSap.StartsWith("-"))
                {
                    return new { mensaje = "Error al conectar a SAP", detalle = loginSap };
                }

                var RUC = await _context.Cliente.Where(p => p.Id == request.Cliente.Id).FirstOrDefaultAsync(); ;

                var numeroClienteSAP = RUC.code;

                var idsProductos = request.Productos.Select(p => p.Id).ToList();

                var idListaPrecio = RUC.numeroListaPrecio;

                var productosConPrecio = await (
                    from pro in _context.Producto
                    join list in _context.ListaPrecioDetalle on pro.id equals list.productoId
                    where idsProductos.Contains(pro.code) && list.listaPrecioNumero == idListaPrecio
                    select new
                    {
                        id = pro.id,
                        code = pro.code,
                        nombre = pro.nombre,
                        precio = list.precio
                    }
                ).ToListAsync();

                var documentLines = request.Productos.Select(p =>
                {
                    var productoDb = productosConPrecio.FirstOrDefault(x => x.code == p.Id);
                    return new
                    {
                        ItemCode = productoDb?.code ?? "",
                        Quantity = p.Cantidad,
                        UnitPrice = productoDb?.precio ?? 0
                        //TaxCode = "EXO_IGV",
                        //PriceIncludeTax = "tNO"
                    };
                }).ToList();



                // Mapeo al formato SAP Orders 
                var pedidoSap = new
                {
                    CardCode = numeroClienteSAP,
                    DocObjectCode = "17",
                    DocType = "I",          // ✅ igual que en Postman
                    SYP_TVENTA = "03",      // ✅ debe ser string
                    DocDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    DocDueDate = DateTime.Now.AddDays(15).ToString("yyyy-MM-dd"),
                    TaxDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    GroupNum = 3,           // ✅ número, no string
                    SlpCode = 2,            // ✅ número, no string
                    DocCur = "S/",
                    Comments = request.Observacion ?? "Orden creada vía Service Layer",
                    DocumentLines = documentLines
                };

                var jsonSap = JsonConvert.SerializeObject(pedidoSap);
                var urlSap = UtilsSAP.URL_SAP_PRU + "Orders";


                var respuestaSap = _sapCaller.Post(urlSap, jsonSap, loginSap);

                // 👇 Aquí cambia: la respuesta de Post ya es dynamic o null
                if (respuestaSap == null)
                {
                    return new { mensaje = "Error de conexión con SAP", detalle = "Sin respuesta o error SSL." };
                }

                // Si la respuesta es string, deserialízala, si ya es dynamic, úsala directo
                JObject sapResponse;
                if (respuestaSap is string)
                {
                    sapResponse = JsonConvert.DeserializeObject<JObject>(respuestaSap.ToString());
                }
                else
                {
                    sapResponse = JObject.FromObject(respuestaSap);
                }

                //1️⃣ Validamos si SAP devolvió error
                if (sapResponse["error"]?["code"]?.ToString() == "-2028")
                {
                    // Esperar a que SAP genere el draft
                    await Task.Delay(1500);

                    var today = DateTime.Now.ToString("yyyy-MM-dd");

                    // Traemos hasta 5 borradores creados hoy del mismo cliente (DocObjectCode 17 = Pedido)
                    var urlDrafts = UtilsSAP.URL_SAP_PRU +
                        $"Drafts?$filter=DocObjectCode eq '17' and CardCode eq '{numeroClienteSAP}' and DocDate eq '{today}'" +
                        "&$orderby=DocEntry desc&$top=5";

                    var respDraft = _sapCaller.Get(urlDrafts, loginSap);

                    var jsonDrafts = JsonConvert.DeserializeObject<JObject>(respDraft.ToString());
                    var drafts = jsonDrafts["value"]?.ToList();

                    if (drafts == null || drafts.Count == 0)
                    {
                        return new
                        {
                            mensaje = "⚠️ Pedido quedó en borrador (Error 2028), pero no se encontró ningún draft"
                        };
                    }

                    string draftSeleccionado = null;

                    // 🔍 Aquí comparas con tu base de datos para evitar duplicados
                    foreach (JToken d in drafts)
                    {
                        var docEntryStr = d["DocEntry"]?.ToString();

                        bool existeEnBD = await _context.Pedido
                            .AnyAsync(x => x.draftEntry == docEntryStr);

                        if (!existeEnBD)
                        {
                            draftSeleccionado = docEntryStr;
                            break;
                        }
                    }


                    // Si todos existían, tomar el más reciente igualmente
                    if (draftSeleccionado == null)
                    {
                        draftSeleccionado = drafts.First()["DocEntry"]?.ToString();
                    }

                    // 👉 Aquí podrías registrar el draft en tu BD local
                    /*
                    _context.PedidosSAP.Add(new PedidoSAP {
                        DraftEntrySAP = draftSeleccionado,
                        Fecha = DateTime.Now,
                        CardCode = numeroClienteSAP
                    });
                    await _context.SaveChangesAsync();
                    */

                    return new
                    {
                        mensaje = "⚠️ Pedido quedó en borrador pendiente de aprobación",
                        numeroDraftSAP = draftSeleccionado
                    };
                }
                else if (sapResponse["error"] != null)
                {
                    return new
                    {
                        mensaje = "❌ Error al registrar pedido en SAP",
                        detalle = sapResponse["error"]["message"]?["value"]?.ToString()
                    };
                }


                // 2️⃣ Obtenemos número de pedido de SAP (DocNum o DocEntry)
                var numeroDraftSAP = sapResponse["DocEntry"]?.ToString();
                var estadoPedidoSAP = sapResponse["DocumentStatus"]?.ToString();
                var totalPedidoSAP = sapResponse["DocTotal"]?.ToString();

                if (string.IsNullOrEmpty(numeroDraftSAP))
                {
                    return new
                    {
                        mensaje = "❌ SAP no devolvió número de draft, registro abortado."
                    };
                }

                //var solicitudAprobacion = new
                //{
                //    ObjectType = "112", // Drafts
                //    DraftEntry = int.Parse(numeroDraftSAP),
                //    Remarks = "Pedido pendiente de aprobación",
                //    ApprovalTemplatesID = 1 // <-- Ajusta con tu ID real
                //};

                //var jsonAprobacion = JsonConvert.SerializeObject(solicitudAprobacion);
                //var urlAprobacion = UtilsSAP.URL_SAP_PRU + "ApprovalRequests";

                //var respAprobacion = _sapCaller.Post(urlAprobacion, jsonAprobacion, loginSap);

                // 4️⃣ Creamos el pedido local solo si SAP fue exitoso
                var pedido = new Pedido
                {
                    cliente = numeroClienteSAP,
                    numPedido = null,
                    decision = "",
                    items = request.Productos.Count(),
                    monto = decimal.TryParse(totalPedidoSAP, out var montoDecimal) ? montoDecimal : (decimal?)null,
                    avance = 0,
                    situacion = estadoPedidoSAP,
                    FechaRegistro = DateTime.UtcNow.AddHours(-5),
                    UsuarioRegistro = nombreVendedor,
                    FechaModificacion = null,
                    UsuarioModificacion = null,
                    estado = 1,
                    draftEntry = numeroDraftSAP
                };

                _context.Pedido.Add(pedido);
                await _context.SaveChangesAsync();


                //foreach(var item in request.Productos)
                //{

                //}

                var productosPDF = productosConPrecio.Select(x => (dynamic)new { x.id, x.code, x.nombre, x.precio }).ToList();

                var pdf = GenerarPDFPedido(productosPDF, request, numeroDraftSAP);

                var usuarioCorreo = nombreVendedor + "@trba.pe";
                string asunto = $"Pedido registrado - N° {numeroDraftSAP}";
                string cuerpo = $"<p>El número de pedido <strong>{numeroDraftSAP}</strong> fue registrado exitosamente pendiente aprobación" +
                $" para el cliente <strong>{RUC.nombre}</strong> con correo <strong>{RUC.correoContacto}</strong>.<br/>";

                // Mostrar solo si hay comentario
                if (!string.IsNullOrWhiteSpace(request.Observacion))
                {
                    cuerpo += $"Comentario: {request.Observacion.Trim()}<br/>";
                }
                var correo = request.Cliente.CorreoAdicional;

                // 🔹 Destinatarios principales
                var para = "felipe.saavedra@trba.pe";
                var cc = "renzo.lopez@trba.pe;felipe.saavedra@trba.pe";

                // 🔹 Si el cliente tiene correo adicional, lo añadimos al CC
                if (!string.IsNullOrWhiteSpace(correo))
                {
                    cc += $";{correo}";
                }

                // 🔹 Enviar correo en background
                _ = Task.Run(() =>
                    _emailService.EnviarCorreo(usuarioCorreo, para, cc, asunto, cuerpo, user, password)
                );

                return new
                {
                    mensaje = "✅ Borrador de pedido creado correctamente en SAP y registrado localmente",
                    pedido.id,
                    numeroDraftSAP,
                    Cliente = request.Cliente
                };

            }
            catch (Exception ex)
            {
                return new { mensaje = "Error al obtener productos", detalle = ex.Message };
            }
        }


        public async Task<List<int>> ListaPendientesAsync()
        {
            var codigosPendientes = await _context.Pedido
                .Where(p => p.estado == 1 && p.draftEntry != null && p.draftEntry != "")
                .Select(p => Convert.ToInt32(p.draftEntry))
                .ToListAsync();

            return codigosPendientes;
        }

        public async Task<object> EliminarPedidosRechazados(List<int> rechazados)
        {
            var pedidosRechazados = await _context.Pedido
                        .Where(p => rechazados.Contains(Convert.ToInt32(p.draftEntry)))
                        .ToListAsync();

            foreach (var pedido in pedidosRechazados)
            {
                pedido.estado = 0;
                pedido.FechaModificacion = DateTime.UtcNow.AddHours(-5);
                pedido.UsuarioModificacion = "Sincronizador";
            }

            await _context.SaveChangesAsync();
            return pedidosRechazados;
        }


        public async Task<object> GenerarPedidoDesdeDraftAsync(int draftEntry)
        {
            try
            {
                // 1️⃣ Consultar el Draft original desde SAP
                var draft = await _sl.Request($"Drafts({draftEntry})").GetAsync<JObject>();

                if (draft == null)
                    return new { mensaje = $"No se encontró el draft {draftEntry} en SAP." };

                // 2️⃣ Crear el pedido real (Orders) a partir del draft aprobado
                var body = new { DraftEntry = draftEntry };

                var result = await _sl.Request("DraftsService_SaveDraftToDocument")
                    .PostAsync<JObject>(body);

                // 3️⃣ Obtener número del nuevo pedido
                var orderDocEntry = result?["DocEntry"]?.ToString();

                if (string.IsNullOrEmpty(orderDocEntry))
                {
                    return new { mensaje = $"No se pudo generar el pedido desde el draft {draftEntry}." };
                }

                // 4️⃣ Actualizar el registro local
                var pedidoLocal = await _context.Pedido.FirstOrDefaultAsync(p => p.draftEntry == draftEntry.ToString());
                if (pedidoLocal != null)
                {
                    pedidoLocal.numPedido = orderDocEntry;
                    pedidoLocal.situacion = "Aprobado";
                    pedidoLocal.FechaModificacion = DateTime.UtcNow.AddHours(-5);
                    pedidoLocal.UsuarioModificacion = "Sincronizador";
                    await _context.SaveChangesAsync();
                }

                return new
                {
                    mensaje = $"✅ Pedido SAP generado correctamente (Draft: {draftEntry} → Order: {orderDocEntry})",
                    draftEntry,
                    orderDocEntry
                };
            }
            catch (Exception ex)
            {
                return new
                {
                    mensaje = $"❌ Error al generar pedido desde draft {draftEntry}",
                    detalle = ex.Message
                };
            }
        }

        //public async Task<object> GuardarPrePedido(PrePedidoRegistro request)
        //{
        //    try
        //    {
        //        var nuevoPrePedido = new PrePedido
        //        {
        //            uid = request.id.ToString(),
        //            clienteId = request.pedido.cliente.id,
        //            tiendaId = request.pedido.cliente.tienda,
        //            condicionId = request.pedido.cliente.condicion,
        //            direccionAdicional = request.pedido.cliente.direccionAdicional,
        //            correoAdicional = request.pedido.cliente.correoAdicional,
        //            observacion = request.pedido.observacion,
        //            recojoInmediato = request.pedido.recojoInmediato,
        //            monto = request.monto,
        //            fecha = request.fecha.Date
        //        };

        //        _context.PrePedido.Add(nuevoPrePedido);
        //        await _context.SaveChangesAsync();

        //        if (request.pedido.productos != null)
        //        {
        //            var producto = new ProductoPorPrePedido
        //            {
        //                productoId = request.pedido.productos.id,
        //                prePedidoId = nuevoPrePedido.id,
        //                cantidad = request.pedido.productos.cantidad
        //            };

        //            _context.ProductoPorPrePedido.Add(producto);
        //            await _context.SaveChangesAsync();
        //        }

        //        return new
        //        {
        //            mensaje = "✔ Pre-Pedido registrado correctamente",
        //            prePedidoId = nuevoPrePedido.id,
        //            uid = nuevoPrePedido.uid
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        return new
        //        {
        //            mensaje = "❌ Error al guardar el Pre-Pedido",
        //            detalle = ex.Message
        //        };
        //    }
        //}

        
        public byte[] GenerarPDFPedido(List<dynamic> productosConPrecio,PedidoRegistro request,string numeroDraftSAP)
        {
            using (var ms = new MemoryStream())
            {
                var document = new Document(PageSize.A4, 40, 40, 40, 40);
                PdfWriter.GetInstance(document, ms);
                document.Open();

                // Título
                var titulo = new Paragraph("Detalle de Pedido " + numeroDraftSAP,
                    new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD));
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 20;
                document.Add(titulo);

                // Tabla: 5 columnas
                PdfPTable tabla = new PdfPTable(5);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(new float[] { 15, 40, 10, 15, 20 });

                // Encabezados
                Font fontHeader = new Font(Font.FontFamily.HELVETICA, 11, Font.BOLD);
                tabla.AddCell(new PdfPCell(new Phrase("Código", fontHeader)));
                tabla.AddCell(new PdfPCell(new Phrase("Descripción", fontHeader)));
                tabla.AddCell(new PdfPCell(new Phrase("Cantidad", fontHeader)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                tabla.AddCell(new PdfPCell(new Phrase("P.Unit", fontHeader)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                tabla.AddCell(new PdfPCell(new Phrase("P.Total", fontHeader)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                decimal totalUnitario = 0;
                decimal totalGeneral = 0;

                Font fontBody = new Font(Font.FontFamily.HELVETICA, 10);

                foreach (var p in productosConPrecio)
                {
                    decimal precioUnitario = p.Precio ?? 0;
                    decimal precioTotal = precioUnitario * p.Cantidad;

                    totalUnitario += precioUnitario;
                    totalGeneral += precioTotal;

                    tabla.AddCell(new PdfPCell(new Phrase(p.Id.ToString(), fontBody)));
                    tabla.AddCell(new PdfPCell(new Phrase(p.Nombre, fontBody)));
                    tabla.AddCell(new PdfPCell(new Phrase(p.Cantidad.ToString(), fontBody)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                    tabla.AddCell(new PdfPCell(new Phrase(precioUnitario.ToString("N2"), fontBody)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                    tabla.AddCell(new PdfPCell(new Phrase(precioTotal.ToString("N2"), fontBody)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                }

                // Fila final (totales)
                Font fontTotal = new Font(Font.FontFamily.HELVETICA, 11, Font.BOLD);

                PdfPCell celdaVacia = new PdfPCell(new Phrase(""));
                celdaVacia.Border = Rectangle.NO_BORDER;

                tabla.AddCell(celdaVacia); // columna vacía
                tabla.AddCell(new PdfPCell(new Phrase("Totales:", fontTotal)));
                tabla.AddCell(new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER });
                tabla.AddCell(new PdfPCell(new Phrase(totalUnitario.ToString("N2"), fontTotal)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                tabla.AddCell(new PdfPCell(new Phrase(totalGeneral.ToString("N2"), fontTotal)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                document.Add(tabla);

                document.Close();
                return ms.ToArray();
            }
        }



        public async Task<ActionResult<List<PedidosClienteResponseDTO>>> listadoPedidosCliente(string codVendedor, string periodoInicio, string periodoFin)
        {
                var parametros = new[]
                {
                    new SqlParameter("@CodVendedor", codVendedor),
                    new SqlParameter("@PeriodoInicio", periodoInicio),
                    new SqlParameter("@PeriodoFin", periodoFin)
                };

            var data = await _context.PedidosClienteDTO
                .FromSqlRaw(
                    "EXEC CLOUD.dbo.usp_ObtenerPedidosClienteAppVentas @CodVendedor, @PeriodoInicio, @PeriodoFin",
                    parametros)
                .ToListAsync();

            var response = data
                .GroupBy(x => new
                {
                    x.id,
                    x.periodo,
                    x.ruc,
                    x.cliente,
                    x.numeroPedido,
                    x.recojoInmediato,
                    x.estadoPedido,
                    fechaCreacion = x.fechaCreacion.ToString("dd/MM/yyyy"),
                    fechaAprobacion = x.fechaAprobacion?.ToString("dd/MM/yyyy")
                })
                .Select(g => new PedidosClienteResponseDTO
                {
                    id = g.Key.id.ToString(),
                    periodo = g.Key.periodo,
                    ruc = g.Key.ruc.Trim(),
                    cliente = g.Key.cliente.Trim(),
                    numeroPedido = g.Key.numeroPedido,
                    fechaCreacion = g.Key.fechaCreacion,
                    recojoInmediato = g.Key.recojoInmediato,
                    estadoPedido = int.TryParse(g.Key.estadoPedido?.Trim(), out var estadoPedido)
                        ? estadoPedido
                        : 1,
                    fechaAprobacion = g.Key.fechaAprobacion,
                    aprobado = g.Key.estadoPedido?.Trim() == "2",
                    productos = g.Select(p => new ProductosPedidoClienteDTO
                    {
                        producto = p.producto.Trim(),
                        codigo = p.codigo.Trim(),
                        color = p.color,
                        cantidadSolicitada = p.cantidadSolicitada,
                        cantidadFacturada = p.cantidadFacturada,
                        cantidadSuspendida = p.cantidadSuspendida
                    }).ToList()
                })
                .ToList();

            return response;
        }



    }
}
