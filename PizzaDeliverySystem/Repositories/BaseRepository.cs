using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Repositories;

// Inheritance: every repository reuses these helpers.
public abstract class BaseRepository
{
    // Encapsulation: the database is private, children only get Open().
    private readonly IDatabase _database;

    protected BaseRepository(IDatabase database)
    {
        _database = database;
    }

    protected SqlConnection Open()
    {
        return _database.Open();
    }

    // C# null has to be sent to the database as DBNull.
    protected static void AddValue(SqlCommand command, string name, object? value)
    {
        if (value == null)
        {
            command.Parameters.AddWithValue(name, DBNull.Value);
        }
        else
        {
            command.Parameters.AddWithValue(name, value);
        }
    }

    // Same as AddValue, but removes extra spaces first.
    protected static void AddText(SqlCommand command, string name, string? text)
    {
        if (text != null)
        {
            text = text.Trim();
        }

        AddValue(command, name, text);
    }

    protected static bool HasRows(SqlCommand command)
    {
        int count = (int)command.ExecuteScalar();
        return count > 0;
    }
}
