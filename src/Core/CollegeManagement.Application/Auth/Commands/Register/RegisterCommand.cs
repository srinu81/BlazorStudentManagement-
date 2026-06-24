using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using MediatR;

namespace CollegeManagement.Application.Auth.Commands.Register;

/// <summary>Creates a new user in the given role. Returns the new user id.</summary>
public record RegisterCommand(string Email, string Password, string FullName, string Role) : IRequest<string>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.CreateUserAsync(
            request.Email, request.Password, request.FullName, request.Role, cancellationToken);

        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join("; ", result.Errors));
        }

        return result.UserId!;
    }
}
