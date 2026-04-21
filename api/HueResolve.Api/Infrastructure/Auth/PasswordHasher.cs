using System.Security.Cryptography;

namespace HueResolve.Api.Infrastructure.Auth;

public sealed class PasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    public string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA512, KeySize);

        return string.Join('.', Convert.ToBase64String(salt), Convert.ToBase64String(key));
    }

    public bool VerifyPassword(string hash, string password)
    {
        var segments = hash.Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length != 2)
        {
            return false;
        }

        var salt = Convert.FromBase64String(segments[0]);
        var expected = Convert.FromBase64String(segments[1]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA512, expected.Length);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
