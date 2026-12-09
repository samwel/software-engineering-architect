using System.IdentityModel.Tokens.Jwt;
using ApiControllers.Api.Models.Contracts;
using ApiControllers.Api.Security;
using ApiControllers.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiControllers.Api.Controllers;

/// <summary>Creates and manages customer records.</summary>
[ApiController]
[Route("api/customers")]
[Authorize(Policy = "CustomerAccess")]
[Produces("application/json")]
public sealed class CustomersController(ICustomerService customerService) : ControllerBase
{
    /// <summary>Lists all customers visible to the authenticated account.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var customers = await customerService.GetAllAsync(
            userId,
            CanManageAllCustomers(),
            cancellationToken);
        return Ok(customers);
    }

    /// <summary>Gets one customer record by ID.</summary>
    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CustomerResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var customer = await customerService.GetByIdAsync(
            id,
            userId,
            CanManageAllCustomers(),
            cancellationToken);
        return Ok(customer);
    }

    /// <summary>Creates a customer record for the authenticated account.</summary>
    [HttpPost]
    [Authorize(Policy = "CustomerCreate")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CustomerResponse>> Create(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var customer = await customerService.CreateAsync(
            request,
            userId,
            User.IsInRole(RoleNames.Admin),
            cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    /// <summary>Updates a customer record while enforcing owner and role restrictions.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CustomerResponse>> Update(
        int id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var customer = await customerService.UpdateAsync(
            id,
            request,
            userId,
            CanManageAllCustomers(),
            User.IsInRole(RoleNames.Admin),
            cancellationToken);
        return Ok(customer);
    }

    /// <summary>Deletes a customer record. Only administrators may call this endpoint.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await customerService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private string? CurrentUserId() =>
        User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

    private bool CanManageAllCustomers() =>
        User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Staff);
}
