using Microsoft.Data.SqlClient;
using StudentPortal.Entities;

namespace StudentPortal.DAL;

public class UserRepository
{
    public UserAccount? GetByUsername(string username)
    {
        const string sql = @"SELECT UserId, Username, PasswordHash, PasswordSalt, Role
                             FROM dbo.Users WHERE Username = @Username";
        using var connection = DbConnectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Username", username);
        connection.Open();

        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;

        return new UserAccount
        {
            UserId = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            PasswordSalt = reader.GetString(3),
            Role = reader.GetString(4)
        };
    }
}
