using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Auth.Commands.Login;
using CollegeManagement.Application.Auth.Commands.Register;
using CollegeManagement.Contracts.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _mediator;

    public AuthController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Authenticates a user and returns a JWT access token.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginCommand(request.Email, request.Password), ct);
        return Ok(result);
    }

    /// <summary>Creates a new staff/admin user. Admin only.</summary>
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var userId = await _mediator.Send(
            new RegisterCommand(request.Email, request.Password, request.FullName, request.Role), ct);

        return CreatedAtAction(nameof(Register), new { id = userId }, new { id = userId });
    }

    /// <summary>Returns the current authenticated user's claims (handy for verifying auth).</summary>
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            Email = User.Identity?.Name,
            Roles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value)
        });
    }
}
