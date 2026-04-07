namespace TaqwaTrack.Application.Authentication;

public interface IIdentityService
{
    Task<AuthResult> RegisterAsync(RegisterUserRequest request);

    Task<AuthResult> LoginAsync(LoginUserRequest request);

    Task LogoutAsync();
}
