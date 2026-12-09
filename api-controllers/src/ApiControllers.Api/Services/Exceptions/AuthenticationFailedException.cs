namespace ApiControllers.Api.Services.Exceptions;

public sealed class AuthenticationFailedException()
    : Exception("The email or password is incorrect.")
{
}
