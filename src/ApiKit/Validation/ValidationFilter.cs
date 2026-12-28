using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace ApiKit.Validation;

public sealed class ValidationFilter<TRequest>(IValidator<TRequest> validator) : IEndpointFilter
    where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();
        if (request is null) return await next(context);

        var result = await validator.ValidateAsync(request, context.HttpContext.RequestAborted);

        if (result.IsValid)
            return await next(context);

        var errors = result.ToDictionary()
            .ToDictionary(
                kvp => string.Join('.', kvp.Key
                    .Split('.')
                    .Select(JsonNamingPolicy.SnakeCaseLower.ConvertName)),
                kvp => kvp.Value);

        return Results.ValidationProblem(
            errors,
            statusCode: StatusCodes.Status422UnprocessableEntity,
            title: "Validation failed.");
    }
}