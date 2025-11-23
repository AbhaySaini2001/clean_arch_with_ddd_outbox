using FluentValidation;
using SchoolERP.Api.Common.Exceptions;
using SchoolERP.Api.Common.Models;
using System.Net;
using System.Text.Json;

namespace SchoolERP.Api.Middleware
{
    public class ExceptionHandlingMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException ex)
            {
                await HandleValidationExceptionAsync(context, ex);
            }
            catch (NotFoundException ex)
            {
                await HandleNotFoundExceptionAsync(context, ex);
            }
            catch (BusinessRuleException ex)
            {
                await HandleBusinessRuleExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                await HandleUnknownExceptionAsync(context, ex);
            }
        }

        private static Task HandleValidationExceptionAsync(HttpContext context, ValidationException ex)
        {
            var response = new ErrorResponse(
                message: "Validation failed.",
                statusCode: (int)HttpStatusCode.BadRequest,
                errors: ex.Errors.Select(e => e.ErrorMessage).ToList()
            );

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private static Task HandleNotFoundExceptionAsync(HttpContext context, NotFoundException ex)
        {
            var response = new ErrorResponse(
                message: ex.Message,
                statusCode: (int)HttpStatusCode.NotFound
            );

            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private static Task HandleBusinessRuleExceptionAsync(HttpContext context, BusinessRuleException ex)
        {
            var response = new ErrorResponse(
                message: ex.Message,
                statusCode: (int)HttpStatusCode.BadRequest
            );

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private static Task HandleUnknownExceptionAsync(HttpContext context, Exception ex)
        {
            var response = new ErrorResponse(
                message: "An unexpected error occurred.",
                statusCode: (int)HttpStatusCode.InternalServerError
            );

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
