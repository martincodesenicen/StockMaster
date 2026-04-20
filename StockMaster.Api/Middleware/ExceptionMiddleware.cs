using System.Net;
using System.Text.Json;
using StockMaster.Application.Exceptions;

namespace StockMaster.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // Sigue el camino normal
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocurrió un error no controlado.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new ErrorDetails
        {
            StatusCode = context.Response.StatusCode,
            Message = "Error interno del servidor. Intente más tarde.",
            Details = exception.Message // En producción esto se debería ocultar
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}