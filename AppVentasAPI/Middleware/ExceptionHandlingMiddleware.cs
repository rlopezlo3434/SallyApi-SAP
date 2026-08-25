using System.Net;

namespace AppVentasAPI.Middleware
{
    /// <summary>
    /// Última barrera de manejo de errores del pipeline HTTP. Captura únicamente las
    /// excepciones que ningún controlador o servicio atendió, registra el detalle en
    /// el logger del servidor y devuelve al cliente una respuesta genérica con un
    /// identificador de seguimiento. No reemplaza las validaciones ni los errores
    /// funcionales controlados por cada caso de uso.
    /// </summary>
    public sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Continúa con el siguiente middleware y, finalmente, con el controlador.
                await _next(context);
            }
            catch (Exception exception)
            {
                // El detalle técnico queda en logs; no se expone el stack trace al frontend.
                _logger.LogError(exception, "Error no controlado en {Method} {Path}", context.Request.Method, context.Request.Path);
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(new
                {
                    title = "No fue posible completar la operación.",
                    status = context.Response.StatusCode,
                    traceId = context.TraceIdentifier
                });
            }
        }
    }
}
