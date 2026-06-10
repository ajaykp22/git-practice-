using System.Net;
using System.Text.Json;
using Timesheet.Application.Common.Exceptions;

namespace Timesheet.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BusinessException ex)
            {
                await HandleExceptionAsync(context, ex.Message, HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {
                //await HandleExceptionAsync(context, "Internal Server Error", HttpStatusCode.InternalServerError);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 500;

                await context.Response.WriteAsync(ex.ToString());
            }
        }

        private static Task HandleExceptionAsync(
            HttpContext context,
            string message,
            HttpStatusCode statusCode)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                error = message,
                status = statusCode.ToString()
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}