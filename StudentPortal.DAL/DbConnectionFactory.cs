using Microsoft.Data.SqlClient;

namespace StudentPortal.DAL;

public static class DbConnectionFactory
{
    private const string ConnectionString =
        @"Server=.\SQLEXPRESS;Database=StudentPortalDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection CreateConnection() => new SqlConnection(ConnectionString);
}