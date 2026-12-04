using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Uma;

public static class Auth
{
    public const int MaxTries = 5;

    // Wait time for the 1st, 2nd and 3rd+ lockout, in seconds
    static readonly int[] LockSteps = { 30, 120, 600 };
    public static int LockFor(int lockoutsSoFar) => LockSteps[Math.Min(lockoutsSoFar, LockSteps.Length - 1)];
    public const string TempPin = "1234";
    const int Iterations = 100_000;

    public static bool IsAdminRole(string? role) =>
        role != null && Regex.IsMatch(role, "owner|manager|admin", RegexOptions.IgnoreCase);

    public static bool IsAdminUser(ClaimsPrincipal user) => user.IsInRole("Admin");

    public static bool ValidPin(string? pin) => pin is { Length: 4 } && pin.All(char.IsAsciiDigit);
    public static bool WeakPin(string pin) => pin == TempPin || pin.Distinct().Count() == 1;

    public static string Hash(string pin)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(pin, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string pin, string? stored)
    {
        var parts = stored?.Split('.');
        if (parts is not { Length: 3 } || !int.TryParse(parts[0], out var iter)) return false;
        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(pin, salt, iter, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    // What Staff may call. Everything else is Admin only.
    public static bool StaffMayCall(string method, string path)
    {
        path = path.TrimEnd('/').ToLowerInvariant();
        return method.ToUpperInvariant() switch
        {
            "GET" => path is "/api/meta" or "/api/count" or "/api/inventory" or "/api/logistics",
            "POST" => path is "/api/stock_in" or "/api/stock_out",
            "PATCH" => Regex.IsMatch(path, @"^/api/delivery/\d+/arrived$"),
            _ => false,
        };
    }

    public static bool StaffMayOpen(string path) =>
        path.EndsWith("/inventory.html", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith("/logistics.html", StringComparison.OrdinalIgnoreCase);
}