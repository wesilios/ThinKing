using Microsoft.Data.SqlClient;

namespace ThinKing.Sovereign.Infrastructure.DataAccess;

public class ThinKingSovereignConnectionFactory : IThinKingSovereignConnectionFactory
{
    private readonly string _connectionString;

    public ThinKingSovereignConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}

public interface IThinKingSovereignConnectionFactory
{
    SqlConnection CreateConnection();
}