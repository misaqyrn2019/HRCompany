using HRCompany.Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace HRCompany.Application.Security;

public static class PersonnelPasswords
{
    private const string HashPrefix = "identity:";
    private static readonly PasswordHasher<Personnel> Hasher = new();

    public static string Hash(Personnel user, string password) =>
        HashPrefix + Hasher.HashPassword(user, password);

    public static bool Matches(Personnel user, string? password)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(user.Password))
            return false;

        return user.Password.StartsWith(HashPrefix, StringComparison.Ordinal)
            ? Hasher.VerifyHashedPassword(user, user.Password[HashPrefix.Length..], password)
                != PasswordVerificationResult.Failed
            : user.Password == password;
    }
}
