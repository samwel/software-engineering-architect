using ApiControllers.Api.Models.Contracts;
using ApiControllers.Api.Security;
using ApiControllers.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiControllers.Api.Controllers;

/// <summary>Administrative account and role-management endpoints.</summary>
[ApiController]
[Route("api/admin")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public sealed class AdminController(IAdminService adminService) : ControllerBase
{
    public const string UserByIdRouteName = "GetAdminUserById";

    /// <summary>Lists registered accounts and their roles.</summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetUsers(
        CancellationToken cancellationToken)
    {
        var users = await adminService.GetUsersAsync(cancellationToken);
        return Ok(users);
    }

    /// <summary>Gets one registered account by ID.</summary>
    [HttpGet("users/{userId}", Name = UserByIdRouteName)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<UserResponse>> GetUserById(
        string userId,
        CancellationToken cancellationToken)
    {
        var user = await adminService.GetUserAsync(userId, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    /// <summary>Adds an administrative role to an account.</summary>
    [HttpPost("users/{userId}/roles")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AddRole(
        string userId,
        AddUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        await adminService.AddRoleAsync(userId, request.Role, cancellationToken);
        return NoContent();
    }
}
