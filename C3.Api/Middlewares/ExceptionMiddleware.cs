using System.Net;
using Microsoft.Data.SqlClient;

namespace C3.Api.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (KeyNotFoundException ex)
        {
            await HandleError(httpContext, HttpStatusCode.NotFound, ex.Message);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            if (httpContext.Request.Method == HttpMethods.Delete)
            {
                await HandleError(httpContext, HttpStatusCode.Conflict, "No se puede eliminar porque tiene registros asociados.");
            }
            else
            {
                await HandleError(httpContext, HttpStatusCode.BadRequest, "El ID relacionado no existe.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en el servidor.");
            await HandleError(httpContext, HttpStatusCode.InternalServerError, "Error interno del servidor.");
        }
    }

    private static async Task HandleError(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsJsonAsync(new { statusCode = (int)statusCode, message });
    }
}
