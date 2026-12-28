using Microsoft.AspNetCore.Http;

namespace ApiKit.Exceptions;

public sealed class NotFoundException(string resource, object id)
    : AppException(StatusCodes.Status404NotFound, $"{resource} with id '{id}' was not found.");