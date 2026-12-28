using Microsoft.AspNetCore.Http;

namespace ApiKit.Exceptions;

public sealed class ConflictException(string message) : AppException(StatusCodes.Status409Conflict, message);