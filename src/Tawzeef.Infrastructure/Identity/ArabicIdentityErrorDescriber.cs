using Microsoft.AspNetCore.Identity;

namespace Tawzeef.Infrastructure.Identity;

/// <summary>Confirmed 2026-11-29: every user-facing message in this app should be simple
/// Egyptian-colloquial Arabic, not English and not formal/classical Arabic — ASP.NET Identity's
/// own default <see cref="IdentityErrorDescriber"/> only ever produces English ("Passwords must
/// have at least one digit ('0'-'9').", "Email 'x' is already taken.", ...), and that English
/// reaches a real user verbatim (RegisterJobSeekerAsync/RegisterEmployerAsync/AcceptStaffInviteAsync/
/// SeedSuperAdminAsync all surface <c>IdentityResult.Errors.Select(e =&gt; e.Description)</c>
/// straight through <see cref="Tawzeef.Application.Common.ServiceResult.Invalid(IEnumerable{string})"/>).
/// This app never uses ASP.NET Identity's Role features (RBAC here is the custom
/// UserOfficeMembership/StaffPermissionGrant model — PermissionChecker's own doc comment), so the
/// Role-related overrides below are translated for completeness but never actually fire.</summary>
public class ArabicIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError() => new()
    {
        Code = nameof(DefaultError),
        Description = "حصل خطأ غير متوقع — حاول تاني.",
    };

    public override IdentityError ConcurrencyFailure() => new()
    {
        Code = nameof(ConcurrencyFailure),
        Description = "البيانات اتغيّرت من مكان تاني في نفس الوقت — حدّث الصفحة وجرّب تاني.",
    };

    public override IdentityError PasswordMismatch() => new()
    {
        Code = nameof(PasswordMismatch),
        Description = "كلمة المرور غلط.",
    };

    public override IdentityError InvalidToken() => new()
    {
        Code = nameof(InvalidToken),
        Description = "الرابط أو الكود ده غير صالح أو منتهي الصلاحية.",
    };

    public override IdentityError RecoveryCodeRedemptionFailed() => new()
    {
        Code = nameof(RecoveryCodeRedemptionFailed),
        Description = "كود الاسترجاع ده مش شغال.",
    };

    public override IdentityError LoginAlreadyAssociated() => new()
    {
        Code = nameof(LoginAlreadyAssociated),
        Description = "في حساب تاني مرتبط ببيانات الدخول دي بالفعل.",
    };

    public override IdentityError InvalidUserName(string? userName) => new()
    {
        Code = nameof(InvalidUserName),
        Description = "رقم الهاتف أو اسم المستخدم ده غير صالح.",
    };

    public override IdentityError InvalidEmail(string? email) => new()
    {
        Code = nameof(InvalidEmail),
        Description = "البريد الإلكتروني ده غير صالح.",
    };

    public override IdentityError DuplicateUserName(string userName) => new()
    {
        Code = nameof(DuplicateUserName),
        Description = "رقم الهاتف ده مسجل بحساب تاني بالفعل.",
    };

    public override IdentityError DuplicateEmail(string email) => new()
    {
        Code = nameof(DuplicateEmail),
        Description = "البريد الإلكتروني ده مسجل بحساب تاني بالفعل.",
    };

    public override IdentityError InvalidRoleName(string? role) => new()
    {
        Code = nameof(InvalidRoleName),
        Description = "اسم الدور ده غير صالح.",
    };

    public override IdentityError DuplicateRoleName(string role) => new()
    {
        Code = nameof(DuplicateRoleName),
        Description = "الدور ده موجود بالفعل.",
    };

    public override IdentityError UserAlreadyHasPassword() => new()
    {
        Code = nameof(UserAlreadyHasPassword),
        Description = "الحساب ده عنده كلمة مرور بالفعل.",
    };

    public override IdentityError UserLockoutNotEnabled() => new()
    {
        Code = nameof(UserLockoutNotEnabled),
        Description = "ميزة قفل الحساب مش مفعّلة لنوع الحساب ده.",
    };

    public override IdentityError UserAlreadyInRole(string role) => new()
    {
        Code = nameof(UserAlreadyInRole),
        Description = "الحساب ده عنده الدور ده بالفعل.",
    };

    public override IdentityError UserNotInRole(string role) => new()
    {
        Code = nameof(UserNotInRole),
        Description = "الحساب ده معهوش الدور ده.",
    };

    public override IdentityError PasswordTooShort(int length) => new()
    {
        Code = nameof(PasswordTooShort),
        Description = $"كلمة المرور لازم تكون {length} حروف/أرقام على الأقل.",
    };

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => new()
    {
        Code = nameof(PasswordRequiresUniqueChars),
        Description = $"كلمة المرور لازم تحتوي على {uniqueChars} حروف/أرقام مختلفة على الأقل.",
    };

    public override IdentityError PasswordRequiresNonAlphanumeric() => new()
    {
        Code = nameof(PasswordRequiresNonAlphanumeric),
        Description = "كلمة المرور لازم تحتوي على رمز واحد على الأقل، زي ! أو @ أو #.",
    };

    public override IdentityError PasswordRequiresDigit() => new()
    {
        Code = nameof(PasswordRequiresDigit),
        Description = "كلمة المرور لازم تحتوي على رقم واحد على الأقل.",
    };

    public override IdentityError PasswordRequiresLower() => new()
    {
        Code = nameof(PasswordRequiresLower),
        Description = "كلمة المرور لازم تحتوي على حرف إنجليزي صغير واحد على الأقل (a-z).",
    };

    public override IdentityError PasswordRequiresUpper() => new()
    {
        Code = nameof(PasswordRequiresUpper),
        Description = "كلمة المرور لازم تحتوي على حرف إنجليزي كبير واحد على الأقل (A-Z).",
    };
}
