namespace TaqwaTrack.Application.Authentication;

public sealed record RegisterUserRequest(
    string FullName,
    string Email,
    string Password,
    string ConfirmPassword);
