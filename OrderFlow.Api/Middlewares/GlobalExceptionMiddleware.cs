using OrderFlow.Domain.Shared;
using System.Net;
using System.Text.Json;
using FluentValidation;

namespace OrderFlow.Api.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An unexpected error occurred.");
                await HandleExceptionAsync(context, e);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            int statusCode = (int)HttpStatusCode.InternalServerError; // 500
            var result = Result.Failure("An unexpected error occurred in the server.", ErrorType.Failure);

            if (exception is ValidationException validationException)
            {
                statusCode = (int)HttpStatusCode.BadRequest; // 400
                var errors = validationException.Errors.Select(e => e.ErrorMessage);
                var errorMessage = string.Join(" | ", errors);

                result = Result.Failure(errorMessage, ErrorType.Validation);
            }

            context.Response.StatusCode = statusCode;

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var jsonResponse = JsonSerializer.Serialize(result, options);

            return context.Response.WriteAsync(jsonResponse);
        }
    }
}
