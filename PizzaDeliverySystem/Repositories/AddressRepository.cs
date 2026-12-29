using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Repositories;

// Inheritance from BaseRepository, and it fulfils the IAddressRepository promise.
// Every query includes the UserId, so customers can only reach their own addresses.
public class AddressRepository : BaseRepository, IAddressRepository
{
    public AddressRepository(IDatabase database) : base(database)
    {
    }

    public List<Address> GetAll(string userId)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "SELECT * FROM Addresses WHERE UserId = @UserId ORDER BY IsDefault DESC, City", connection);
        AddValue(command, "@UserId", userId);

        var addresses = new List<Address>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            addresses.Add(Read(reader));
        }

        return addresses;
    }

    public Address? Find(int id, string userId)
    {
        using var connection = Open();
        var command = new SqlCommand("SELECT * FROM Addresses WHERE Id = @Id AND UserId = @UserId", connection);
        AddValue(command, "@Id", id);
        AddValue(command, "@UserId", userId);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return Read(reader);
        }

        return null;
    }

    public void Add(Address address)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "INSERT INTO Addresses (UserId, Street, City, State, PostalCode, Landmark, IsDefault) " +
            "VALUES (@UserId, @Street, @City, @State, @PostalCode, @Landmark, @IsDefault)", connection);
        AddParameters(command, address);
        AddValue(command, "@IsDefault", address.IsDefault);
        command.ExecuteNonQuery();
    }

    public bool Update(Address address)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "UPDATE Addresses SET Street = @Street, City = @City, State = @State, " +
            "PostalCode = @PostalCode, Landmark = @Landmark WHERE Id = @Id AND UserId = @UserId", connection);
        AddParameters(command, address);
        AddValue(command, "@Id", address.Id);
        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id, string userId)
    {
        using var connection = Open();
        var command = new SqlCommand("DELETE FROM Addresses WHERE Id = @Id AND UserId = @UserId", connection);
        AddValue(command, "@Id", id);
        AddValue(command, "@UserId", userId);
        return command.ExecuteNonQuery() > 0;
    }

    public bool IsUsed(int id, string userId)
    {
        using var connection = Open();
        var command = new SqlCommand(
            "SELECT COUNT(*) FROM Orders WHERE AddressId = @Id AND UserId = @UserId", connection);
        AddValue(command, "@Id", id);
        AddValue(command, "@UserId", userId);
        return HasRows(command);
    }

    private static void AddParameters(SqlCommand command, Address address)
    {
        AddValue(command, "@UserId", address.UserId);
        AddText(command, "@Street", address.Street);
        AddText(command, "@City", address.City);
        AddText(command, "@State", address.State);
        AddText(command, "@PostalCode", address.PostalCode);
        AddText(command, "@Landmark", address.Landmark);
    }

    // Turns the current row into an Address.
    private static Address Read(SqlDataReader reader)
    {
        var address = new Address();
        address.Id = (int)reader["Id"];
        address.UserId = (string)reader["UserId"];
        address.Street = (string)reader["Street"];
        address.City = (string)reader["City"];
        address.State = reader["State"] as string;
        address.PostalCode = reader["PostalCode"] as string;
        address.Landmark = reader["Landmark"] as string;
        address.IsDefault = (bool)reader["IsDefault"];
        return address;
    }
}
