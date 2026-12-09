namespace ApiControllers.Api.Services.Exceptions;

public sealed class ResourceNotFoundException(string message) : Exception(message)
{
}

public sealed class ResourceConflictException(string message) : Exception(message)
{
}

public sealed class AccessDeniedException(string message) : Exception(message)
{
}

public sealed class IdentityValidationException(
    IReadOnlyDictionary<string, string[]> errors) : Exception("The submitted data is invalid.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
