using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace PatientsApi.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            int statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "Ocurrió un error inesperado.";
            object? details = null;

            switch (ex)
            {
                case DbUpdateConcurrencyException concurrencyEx:
                    statusCode = (int)HttpStatusCode.Conflict;
                    message = "Error de concurrencia. Los datos han sido modificados por otro usuario.";
                    details = concurrencyEx.Entries.Select(e => e.Entity.GetType().Name);
                    break;

                case DbUpdateException dbEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    message = "Error al actualizar la base de datos.";
                    details = dbEx.InnerException?.Message;
                    break;

                case ArgumentException argEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    message = argEx.Message;
                    break;

                case InvalidOperationException invalidOpEx:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = invalidOpEx.Message;
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    message = "Ocurrió un error inesperado.";
                    details = ex.Message;
                    break;
            }

            context.Response.StatusCode = statusCode;

            var result = JsonSerializer.Serialize(new
            {
                Succeeded = false,
                Message = message,
                Details = details
            });

            return context.Response.WriteAsync(result);
        }
    }
}
