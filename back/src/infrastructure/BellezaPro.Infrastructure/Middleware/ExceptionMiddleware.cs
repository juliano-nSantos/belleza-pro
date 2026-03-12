using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Net;
using System.Text.Json;

namespace BellezaPro.Infrastructure.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly ILogger<ExceptionMiddleware> _logger;
        private ValidationResult _validationResult;
        private readonly RequestDelegate _next;        

        public ExceptionMiddleware(ILogger<ExceptionMiddleware> logger, RequestDelegate next)
        {
            _logger = logger;
            _validationResult = new ValidationResult();
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (SqlException sex)
            {
                await HandleExceptionAsync(context, sex);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {         

            Log.Error(exception, "Ocorreu uma excessão. TraceId: {TraceId} Path: {Path}", context.TraceIdentifier, context.Request.Path);

            var code = HttpStatusCode.InternalServerError.GetHashCode();                       

            AddError("Internal server error");
            AddError($"TraceId: {context.TraceIdentifier}");

            var jsonValidationResult = JsonSerializer.Serialize(_validationResult);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = code;

            return context.Response.WriteAsync(jsonValidationResult);
        }

        private void AddError(string errorMessage)
        {
            _validationResult.Errors.Add(new ValidationFailure(string.Empty, errorMessage));
        }
    }
}
