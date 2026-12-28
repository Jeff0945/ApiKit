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
        if (!result.IsValid)
            return Results.ValidationProblem(
                result.ToDictionary(),
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Validation failed.");

        return await next(context);
    }
}