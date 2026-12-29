using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Repositories;

// Inheritance from BaseRepository, and it fulfils the IToppingRepository promise.
public class ToppingRepository : BaseRepository, IToppingRepository
{
    private const string Select = "SELECT Id, Name, ExtraPrice, IsAvailable FROM Toppings ";

    public ToppingRepository(IDatabase database) : base(database)
    {
    }

    public List<Topping> GetAll()
    {
        return ReadList(Select + "ORDER BY Name");
    }

    public List<Topping> GetAvailable()
    {
        return ReadList(Select + "WHERE IsAvailable = 1 ORDER BY Name");
    }

    public Topping? Find(int id)
    {
        using var connection = Open();
        var command = new SqlCommand(Select + "WHERE Id = @Id", connection);
        AddValue(command, "@Id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return Read(reader);
        }

        return null;
    }

    public void Add(Topping topping)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "INSERT INTO Toppings (Name, ExtraPrice, IsAvailable) VALUES (@Name, @ExtraPrice, @IsAvailable)",
            connection);
        AddParameters(command, topping);
        command.ExecuteNonQuery();
    }

    public bool Update(Topping topping)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "UPDATE Toppings SET Name = @Name, ExtraPrice = @ExtraPrice, IsAvailable = @IsAvailable WHERE Id = @Id",
            connection);
        AddParameters(command, topping);
        AddValue(command, "@Id", topping.Id);
        return command.ExecuteNonQuery() > 0;
    }

    public void Delete(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("DELETE FROM Toppings WHERE Id = @Id", connection);
        AddValue(command, "@Id", id);
        command.ExecuteNonQuery();
    }

    public bool IsOrdered(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("SELECT COUNT(*) FROM OrderItemToppings WHERE ToppingId = @Id", connection);
        AddValue(command, "@Id", id);
        return HasRows(command);
    }

    private static void AddParameters(SqlCommand command, Topping topping)
    {
        AddText(command, "@Name", topping.Name);
        AddValue(command, "@ExtraPrice", topping.ExtraPrice);
        AddValue(command, "@IsAvailable", topping.IsAvailable);
    }

    private List<Topping> ReadList(string sql)
    {
        using var connection = Open();
        var command = new SqlCommand(sql, connection);

        var toppings = new List<Topping>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            toppings.Add(Read(reader));
        }

        return toppings;
    }

    // Turns the current row into a Topping.
    private static Topping Read(SqlDataReader reader)
    {
        var topping = new Topping();
        topping.Id = (int)reader["Id"];
        topping.Name = (string)reader["Name"];
        topping.ExtraPrice = (decimal)reader["ExtraPrice"];
        topping.IsAvailable = (bool)reader["IsAvailable"];
        return topping;
    }
}
