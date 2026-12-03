
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EduTrack.CodeFirst.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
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
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }

                await HandleExceptionAsync(
                    context, exception);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            int statusCode;
            string message;

            switch (exception)
            {
                case ArgumentException argumentException:

                    statusCode =
                        StatusCodes.Status400BadRequest;

                    message = argumentException.Message;

                    break;

                case DbUpdateConcurrencyException:

                    statusCode =
                        StatusCodes.Status409Conflict;

                    message =
                        "The record was modified or deleted. Refresh and try again.";

                    break;

                case DbUpdateException dbException
                    when dbException.InnerException
                        is SqlException sqlException &&
                        sqlException.Number is 547 or 2601 or 2627:

                    statusCode =
                        StatusCodes.Status409Conflict;

                    message =
                        "The operation conflicts with database constraints.";

                    break;

                default:

                    statusCode =
                        StatusCodes.Status500InternalServerError;

                    message =
                        "An unexpected server error occurred.";

                    break;
            }

            if (statusCode == 500)
            {
                _logger.LogError(
                    exception,
                    "Unhandled application exception.");
            }
            else
            {
                _logger.LogWarning(
                    "Request rejected with status {StatusCode}.",
                    statusCode);
            }

            context.Response.Clear();

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(new
            {
                success = false,
                statusCode,
                message
            });
        }
    }
}
