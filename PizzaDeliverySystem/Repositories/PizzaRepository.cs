using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Repositories;

// Inheritance from BaseRepository, and it fulfils the IPizzaRepository promise.
public class PizzaRepository : BaseRepository, IPizzaRepository
{
    // Every pizza query reads the same columns: the pizza and its category.
    private const string Columns =
        "p.Id, p.Name, p.Description, p.ImageUrl, p.Price, p.IsAvailable, p.CategoryId, c.Name AS CategoryName " +
        "FROM Pizzas p INNER JOIN Categories c ON c.Id = p.CategoryId ";

    public PizzaRepository(IDatabase database) : base(database)
    {
    }

    public List<Pizza> GetAll()
    {
        using var connection = Open();
        var command = new SqlCommand("SELECT " + Columns + "ORDER BY p.Name", connection);
        return ReadList(command);
    }

    public List<Pizza> GetPopular()
    {
        using var connection = Open();
        var command = new SqlCommand(
            "SELECT TOP 4 " + Columns + "WHERE p.IsAvailable = 1 ORDER BY p.Price DESC", connection);
        return ReadList(command);
    }

    public List<Pizza> Search(int? categoryId, string? search)
    {
        using var connection = Open();
        var command = new SqlCommand();
        command.Connection = connection;
        var sql = "SELECT " + Columns + "WHERE p.IsAvailable = 1 ";

        if (categoryId != null)
        {
            sql += "AND p.CategoryId = @CategoryId ";
            AddValue(command, "@CategoryId", categoryId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += "AND (p.Name LIKE '%' + @Search + '%' OR p.Description LIKE '%' + @Search + '%') ";
            AddValue(command, "@Search", search);
        }

        command.CommandText = sql + "ORDER BY p.Name";
        return ReadList(command);
    }

    public Pizza? Find(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("SELECT " + Columns + "WHERE p.Id = @Id", connection);
        AddValue(command, "@Id", id);

        var pizzas = ReadList(command);
        if (pizzas.Count == 0)
        {
            return null;
        }

        return pizzas[0];
    }

    public void Add(Pizza pizza)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "INSERT INTO Pizzas (Name, Description, ImageUrl, Price, CategoryId, IsAvailable) " +
            "VALUES (@Name, @Description, @ImageUrl, @Price, @CategoryId, @IsAvailable)", connection);
        AddParameters(command, pizza);
        command.ExecuteNonQuery();
    }

    public void Update(Pizza pizza)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "UPDATE Pizzas SET Name = @Name, Description = @Description, ImageUrl = @ImageUrl, " +
            "Price = @Price, CategoryId = @CategoryId, IsAvailable = @IsAvailable WHERE Id = @Id", connection);
        AddParameters(command, pizza);
        AddValue(command, "@Id", pizza.Id);
        command.ExecuteNonQuery();
    }

    public bool ToggleAvailability(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("UPDATE Pizzas SET IsAvailable = 1 - IsAvailable WHERE Id = @Id", connection);
        AddValue(command, "@Id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public void Delete(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("DELETE FROM Pizzas WHERE Id = @Id", connection);
        AddValue(command, "@Id", id);
        command.ExecuteNonQuery();
    }

    public bool IsOrdered(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("SELECT COUNT(*) FROM OrderItems WHERE PizzaId = @Id", connection);
        AddValue(command, "@Id", id);
        return HasRows(command);
    }

    private static void AddParameters(SqlCommand command, Pizza pizza)
    {
        AddText(command, "@Name", pizza.Name);
        AddText(command, "@Description", pizza.Description);
        AddValue(command, "@ImageUrl", pizza.ImageUrl);
        AddValue(command, "@Price", pizza.Price);
        AddValue(command, "@CategoryId", pizza.CategoryId);
        AddValue(command, "@IsAvailable", pizza.IsAvailable);
    }

    // Turns every row into a Pizza.
    private static List<Pizza> ReadList(SqlCommand command)
    {
        var pizzas = new List<Pizza>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var category = new Category();
            category.Id = (int)reader["CategoryId"];
            category.Name = (string)reader["CategoryName"];

            var pizza = new Pizza();
            pizza.Id = (int)reader["Id"];
            pizza.Name = (string)reader["Name"];
            pizza.Description = reader["Description"] as string;
            pizza.ImageUrl = reader["ImageUrl"] as string;
            pizza.Price = (decimal)reader["Price"];
            pizza.IsAvailable = (bool)reader["IsAvailable"];
            pizza.CategoryId = category.Id;
            pizza.Category = category;
            pizzas.Add(pizza);
        }

        return pizzas;
    }
}
