using Npgsql;

namespace MRP.Data;

public class Database
{
    private readonly NpgsqlDataSource _dataSource;

    public Database(string connectionString)
    {
        _dataSource = NpgsqlDataSource.Create(connectionString);
    }

    public NpgsqlConnection OpenConnection() => _dataSource.OpenConnection();
}