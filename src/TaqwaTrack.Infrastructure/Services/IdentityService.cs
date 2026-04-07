using Microsoft.AspNetCore.Identity;
using TaqwaTrack.Application.Authentication;
using TaqwaTrack.Infrastructure.Identity;

namespace TaqwaTrack.Infrastructure.Services;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager)
    : IIdentityService
{
    public async Task<AuthResult> RegisterAsync(RegisterUserRequest request)
    {
        if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            return AuthResult.Failure(["تأكيد كلمة المرور غير مطابق."]);
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var fullName = request.FullName.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            return AuthResult.Failure(["يرجى إدخال الاسم الكامل."]);
        }

        var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            return AuthResult.Failure(["يوجد حساب مسجل بهذا البريد الإلكتروني بالفعل."]);
        }

        var user = new ApplicationUser
        {
            FullName = fullName,
            Email = normalizedEmail,
            UserName = normalizedEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return AuthResult.Failure(createResult.Errors.Select(MapIdentityError));
        }

        await signInManager.SignInAsync(user, isPersistent: false);

        return AuthResult.Success(user.FullName, normalizedEmail);
    }

    public async Task<AuthResult> LoginAsync(LoginUserRequest request)
    {
        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await userManager.FindByEmailAsync(normalizedEmail);

        if (user is null)
        {
            return AuthResult.Failure(["البريد الإلكتروني أو كلمة المرور غير صحيحة."]);
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            return AuthResult.Failure(["تم إيقاف الحساب مؤقتًا بعد عدة محاولات خاطئة. حاول مرة أخرى بعد قليل."]);
        }

        var signInResult = await signInManager.PasswordSignInAsync(
            user.UserName ?? normalizedEmail,
            request.Password,
            request.RememberMe,
            lockoutOnFailure: true);

        if (signInResult.Succeeded)
        {
            return AuthResult.Success(user.FullName, normalizedEmail);
        }

        if (signInResult.IsLockedOut)
        {
            return AuthResult.Failure(["تم إيقاف الحساب مؤقتًا بعد عدة محاولات خاطئة. حاول مرة أخرى بعد قليل."]);
        }

        return AuthResult.Failure(["البريد الإلكتروني أو كلمة المرور غير صحيحة."]);
    }

    public Task LogoutAsync()
    {
        return signInManager.SignOutAsync();
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static string MapIdentityError(IdentityError error)
    {
        return error.Code switch
        {
            "DuplicateEmail" => "يوجد حساب مسجل بهذا البريد الإلكتروني بالفعل.",
            "DuplicateUserName" => "اسم المستخدم هذا مستخدم بالفعل.",
            "InvalidEmail" => "صيغة البريد الإلكتروني غير صحيحة.",
            "PasswordTooShort" => "كلمة المرور يجب ألا تقل عن 6 أحرف.",
            _ => error.Description
        };
    }
}
