namespace TaqwaTrack.Application.Authentication;

public sealed class AuthResult
{
    private AuthResult(bool succeeded, string? displayName, string? email, IReadOnlyCollection<string> errors)
    {
        Succeeded = succeeded;
        DisplayName = displayName;
        Email = email;
        Errors = errors;
    }

    public bool Succeeded { get; }

    public string? DisplayName { get; }

    public string? Email { get; }

    public IReadOnlyCollection<string> Errors { get; }

    public static AuthResult Success(string displayName, string email)
    {
        return new AuthResult(true, displayName, email, Array.Empty<string>());
    }

    public static AuthResult Failure(IEnumerable<string> errors)
    {
        var normalizedErrors = errors
            .Where(static error => !string.IsNullOrWhiteSpace(error))
            .Select(static error => error.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        return new AuthResult(false, null, null, normalizedErrors);
    }
}
