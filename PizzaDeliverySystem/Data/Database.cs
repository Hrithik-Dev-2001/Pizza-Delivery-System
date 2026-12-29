using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Data;

// The one place that knows how to connect to SQL Server.
public class Database : IDatabase
{
    // Encapsulation: the connection string cannot be read from outside.
    private readonly string _connectionString;

    public Database(string connectionString)
    {
        _connectionString = connectionString;
    }

    public SqlConnection Open()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
