using Microsoft.AspNetCore.Identity;

namespace SkillBridge.Services;

public sealed class RussianIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError() => Error(nameof(DefaultError), "Произошла ошибка.");
    public override IdentityError ConcurrencyFailure() => Error(nameof(ConcurrencyFailure), "Ошибка при сохранении данных пользователя.");
    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), "Неверный пароль.");
    public override IdentityError InvalidToken() => Error(nameof(InvalidToken), "Недействительный код подтверждения.");
    public override IdentityError LoginAlreadyAssociated() => Error(nameof(LoginAlreadyAssociated), "С этой учетной записью уже связан другой способ входа.");
    public override IdentityError InvalidUserName(string? userName) => Error(nameof(InvalidUserName), "Имя пользователя имеет недопустимый формат.");
    public override IdentityError InvalidEmail(string? email) => Error(nameof(InvalidEmail), "Адрес электронной почты имеет недопустимый формат.");
    public override IdentityError DuplicateUserName(string? userName) => Error(nameof(DuplicateUserName), "Это имя пользователя уже занято.");
    public override IdentityError DuplicateEmail(string? email) => Error(nameof(DuplicateEmail), "Этот адрес электронной почты уже зарегистрирован.");
    public override IdentityError UserAlreadyHasPassword() => Error(nameof(UserAlreadyHasPassword), "Для учетной записи уже задан пароль.");
    public override IdentityError UserLockoutNotEnabled() => Error(nameof(UserLockoutNotEnabled), "Блокировка входа для этой учетной записи не включена.");
    public override IdentityError UserAlreadyInRole(string? role) => Error(nameof(UserAlreadyInRole), "Пользователь уже состоит в этой роли.");
    public override IdentityError UserNotInRole(string? role) => Error(nameof(UserNotInRole), "Пользователь не состоит в этой роли.");
    public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), $"Пароль должен содержать не менее {length} символов.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Error(nameof(PasswordRequiresUniqueChars), $"Пароль должен содержать не менее {uniqueChars} различных символов.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => Error(nameof(PasswordRequiresNonAlphanumeric), "Пароль должен содержать хотя бы один специальный символ.");
    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), "Пароль должен содержать хотя бы одну цифру.");
    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), "Пароль должен содержать хотя бы одну строчную букву.");
    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), "Пароль должен содержать хотя бы одну заглавную букву.");
    public override IdentityError RecoveryCodeRedemptionFailed() => Error(nameof(RecoveryCodeRedemptionFailed), "Не удалось использовать код восстановления.");

    private static IdentityError Error(string code, string description) => new()
    {
        Code = code,
        Description = description
    };
}
