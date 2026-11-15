using Microsoft.Data.SqlClient;

namespace TaskManager.DAL;

// CREATIONAL PATTERN: Singleton
// One single object that owns the connection string and creates connections.
public sealed class Database
{
    private static readonly Database _instance = new Database();

    private readonly string _connectionString =
        "Server=localhost;Database=TaskManagerDb;Integrated Security=True;TrustServerCertificate=True;";

    private Database() { }

    public static Database Instance
    {
        get { return _instance; }
    }

    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
