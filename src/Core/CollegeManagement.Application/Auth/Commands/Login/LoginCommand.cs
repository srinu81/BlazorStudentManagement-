using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Auth;
using MediatR;

namespace CollegeManagement.Application.Auth.Commands.Login;

/// <summary>Authenticates a user and returns a signed JWT on success.</summary>
public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _tokenGenerator;

    public LoginCommandHandler(IIdentityService identityService, IJwtTokenGenerator tokenGenerator)
    {
        _identityService = identityService;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.ValidateCredentialsAsync(request.Email, request.Password, cancellationToken)
            ?? throw new AuthenticationException();

        var token = _tokenGenerator.Generate(user);

        return new AuthResponse(
            token.Value,
            token.ExpiresAt,
            user.UserId,
            user.Email,
            user.FullName,
            user.Roles);
    }
}
