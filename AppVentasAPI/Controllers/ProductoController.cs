using AppVentasAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class ProductoController : ControllerBase
    {
        private readonly IProductoService _products;

        public ProductoController(IProductoService products) => _products = products;

        [HttpGet("list")]
        public async Task<IActionResult> List(string RUC)
        {
            try { return Ok(await _products.ListarProductos(RUC)); }
            catch (Exception exception) { return StatusCode(500, exception.Message); }
        }

        [HttpGet("imagen/{codigo}")]
        public async Task<IActionResult> Image(string codigo)
        {
            try
            {
                byte[] image = await _products.ObtenerImagen(codigo);
                return image is { Length: > 0 } ? File(image, "image/jpeg") : NotFound();
            }
            catch (Exception exception) { return StatusCode(500, exception.Message); }
        }

        [HttpGet("imagen/base64/{codigo}")]
        public async Task<IActionResult> ImageBase64(string codigo)
        {
            try
            {
                byte[] image = await _products.ObtenerImagen(codigo);
                return image is { Length: > 0 }
                    ? Ok(new { codigo, contentType = "image/jpeg", base64 = Convert.ToBase64String(image) })
                    : NotFound(new { mensaje = "Imagen no encontrada." });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new { mensaje = "Error al obtener imagen.", detalle = exception.Message });
            }
        }

        [HttpGet("imagen/blob/{codigo}")]
        public async Task<IActionResult> ImageBlob(string codigo)
        {
            try
            {
                byte[] image = await _products.ObtenerImagen(codigo);
                return image is { Length: > 0 }
                    ? File(image, DetectarContentType(image))
                    : NotFound(new { mensaje = "Imagen no encontrada." });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new { mensaje = "Error al obtener imagen.", detalle = exception.Message });
            }
        }

        [HttpGet("listar/colores")]
        public async Task<IActionResult> Colors(string codigoProducto)
        {
            try { return Ok(await _products.ListarColoresProducto(codigoProducto)); }
            catch (Exception exception) { return StatusCode(500, exception.Message); }
        }

        [HttpGet("permite-distribucion-empaque")]
        public async Task<IActionResult> AllowsPackageDistribution(string codigoProducto)
        {
            if (string.IsNullOrWhiteSpace(codigoProducto))
                return BadRequest(new { mensaje = "Debe indicar el codigo del producto." });

            try
            {
                bool permite = await _products.PermiteDistribucionEmpaque(codigoProducto);
                return Ok(new { codigoProducto, permiteDistribucionEmpaque = permite });
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        [HttpPost("importar-excel")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(20_000_000)]
        public async Task<IActionResult> ImportExcel(
            IFormFile? archivo,
            CancellationToken cancellationToken)
        {
            if (archivo is null || archivo.Length == 0)
                return BadRequest(new { mensaje = "Debe seleccionar un archivo Excel." });

            if (!string.Equals(Path.GetExtension(archivo.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { mensaje = "El archivo debe tener extensión .xlsx." });

            try
            {
                await using var stream = archivo.OpenReadStream();
                var resultado = await _products.ImportarProductosExcelAsync(stream, cancellationToken);

                return Ok(new
                {
                    mensaje = "Productos importados correctamente.",
                    resultado.FilasLeidas,
                    resultado.FilasInsertadas,
                    resultado.FilasVaciasIgnoradas
                });
            }
            catch (InvalidDataException exception)
            {
                return BadRequest(new { mensaje = exception.Message });
            }
        }

        private static string DetectarContentType(byte[] image)
        {
            if (image.Length >= 4
                && image[0] == 0x89
                && image[1] == 0x50
                && image[2] == 0x4E
                && image[3] == 0x47)
                return "image/png";

            if (image.Length >= 3
                && image[0] == 0xFF
                && image[1] == 0xD8
                && image[2] == 0xFF)
                return "image/jpeg";

            if (image.Length >= 12
                && image[0] == 0x52
                && image[1] == 0x49
                && image[2] == 0x46
                && image[3] == 0x46
                && image[8] == 0x57
                && image[9] == 0x45
                && image[10] == 0x42
                && image[11] == 0x50)
                return "image/webp";

            return "application/octet-stream";
        }
    }
}
