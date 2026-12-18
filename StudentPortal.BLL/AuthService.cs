using System.Security.Cryptography;
using StudentPortal.DAL;
using StudentPortal.Entities;

namespace StudentPortal.BLL;

public class AuthService
{
    private readonly UserRepository _users = new();

    public UserAccount? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Please enter both username and password.");

        var user = _users.GetByUsername(username.Trim());
        if (user == null) return null;

        byte[] salt = Convert.FromBase64String(user.PasswordSalt);
        byte[] expected = Convert.FromBase64String(user.PasswordHash);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actual, expected) ? user : null;
    }
}
