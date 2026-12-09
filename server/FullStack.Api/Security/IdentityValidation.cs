using Microsoft.AspNetCore.Identity;

namespace FullStack.Api.Security;

public static class IdentityValidation
{
    public static IResult ValidationProblem(IEnumerable<IdentityError> errors) =>
        Results.ValidationProblem(errors
            .GroupBy(error => error.Code)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Description).ToArray()));
}
