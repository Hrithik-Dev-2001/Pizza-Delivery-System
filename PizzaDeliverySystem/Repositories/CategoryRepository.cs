using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Repositories;

// Inheritance from BaseRepository, and it fulfils the ICategoryRepository promise.
public class CategoryRepository : BaseRepository, ICategoryRepository
{
    private const string Select = "SELECT Id, Name, Description FROM Categories ";

    public CategoryRepository(IDatabase database) : base(database)
    {
    }

    public List<Category> GetAll()
    {
        return ReadList(Select + "ORDER BY Name");
    }

    public List<Category> GetActive()
    {
        return ReadList(Select + "WHERE IsActive = 1 ORDER BY Name");
    }

    public Category? Find(int id)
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

    public int Add(Category category)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "INSERT INTO Categories (Name, Description, IsActive) OUTPUT INSERTED.Id VALUES (@Name, @Description, 1)",
            connection);
        AddText(command, "@Name", category.Name);
        AddText(command, "@Description", category.Description);
        return (int)command.ExecuteScalar();
    }

    public bool Update(Category category)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "UPDATE Categories SET Name = @Name, Description = @Description WHERE Id = @Id", connection);
        AddText(command, "@Name", category.Name);
        AddText(command, "@Description", category.Description);
        AddValue(command, "@Id", category.Id);
        return command.ExecuteNonQuery() > 0;
    }

    public void Delete(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("DELETE FROM Categories WHERE Id = @Id", connection);
        AddValue(command, "@Id", id);
        command.ExecuteNonQuery();
    }

    public bool HasPizzas(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("SELECT COUNT(*) FROM Pizzas WHERE CategoryId = @Id", connection);
        AddValue(command, "@Id", id);
        return HasRows(command);
    }

    // How many pizzas each category has.
    public Dictionary<int, int> GetPizzaCounts()
    {
        using var connection = Open();
        var command = new SqlCommand(
            "SELECT CategoryId, COUNT(*) AS Total FROM Pizzas GROUP BY CategoryId", connection);

        var counts = new Dictionary<int, int>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            counts[(int)reader["CategoryId"]] = (int)reader["Total"];
        }

        return counts;
    }

    private List<Category> ReadList(string sql)
    {
        using var connection = Open();
        var command = new SqlCommand(sql, connection);

        var categories = new List<Category>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(Read(reader));
        }

        return categories;
    }

    // Turns the current row into a Category.
    private static Category Read(SqlDataReader reader)
    {
        var category = new Category();
        category.Id = (int)reader["Id"];
        category.Name = (string)reader["Name"];
        category.Description = reader["Description"] as string;
        return category;
    }
}
