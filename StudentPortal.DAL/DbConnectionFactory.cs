using Microsoft.Data.SqlClient;

namespace StudentPortal.DAL;

public static class DbConnectionFactory
{
    // Change this connection string if your SQL Server instance has a different name.
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=StudentPortalDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection CreateConnection() => new SqlConnection(ConnectionString);
}
