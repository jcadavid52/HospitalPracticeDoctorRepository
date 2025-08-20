using Azure.Core;
using HospitalPracticeDoctor.Domain.Exceptions;
using Microsoft.Data.SqlClient;
using System.Net;

namespace HospitalPracticeDoctor.Api.Middleware
{
    public class AppExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AppExceptionHandlerMiddleware> _logger;
        private static readonly Dictionary<Type, HttpStatusCode> StatusCodes = new()
        {
            { typeof(DuplicateRegisterException), HttpStatusCode.Conflict },
            { typeof(PropertieLengthException), HttpStatusCode.BadRequest },
            { typeof(PropertieRequiredException), HttpStatusCode.BadRequest },
            { typeof(RegularExpressionsException), HttpStatusCode.BadRequest },
            { typeof(AgeByDocumentTypeException), HttpStatusCode.BadRequest },
            { typeof(BirthDateException), HttpStatusCode.BadRequest },
            { typeof(NotFoundException), HttpStatusCode.NotFound },
        };

        public AppExceptionHandlerMiddleware(RequestDelegate next, ILogger<AppExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error: {Message}", ex.Message);
                object response;

                response = new
                {
                    message = ex.Message
                };

                var result = System.Text.Json.JsonSerializer.Serialize(response);
                context.Response.ContentType = ContentType.ApplicationJson.ToString();
                context.Response.StatusCode = GetStatusCodeForException(ex);
                await context.Response.WriteAsync(result);
            }

        }

        private static int GetStatusCodeForException(Exception ex)
        {
            return StatusCodes.TryGetValue(ex.GetType(), out var statusCode)
                ? (int)statusCode
                : (int)HttpStatusCode.InternalServerError;
        }
    }
}
