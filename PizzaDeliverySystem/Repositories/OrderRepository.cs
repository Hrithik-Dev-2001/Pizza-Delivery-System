using Microsoft.Data.SqlClient;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.Models.Cart;

namespace PizzaDeliverySystem.Repositories;

// Inheritance from BaseRepository, and it fulfils the IOrderRepository promise.
public class OrderRepository : BaseRepository, IOrderRepository
{
    private const string Select =
        "SELECT o.Id, o.UserId, o.OrderDate, o.Status, o.SubTotal, o.DeliveryFee, o.TotalAmount, o.Notes, " +
        "u.FullName, u.Email, u.PhoneNumber, " +
        "a.Street, a.City, a.Landmark, " +
        "p.Status AS PaymentStatus " +
        "FROM Orders o " +
        "INNER JOIN AspNetUsers u ON u.Id = o.UserId " +
        "INNER JOIN Addresses a ON a.Id = o.AddressId " +
        "LEFT JOIN Payments p ON p.OrderId = o.Id ";

    private const string NewestFirst = "ORDER BY o.OrderDate DESC, o.Id DESC";

    public OrderRepository(IDatabase database) : base(database)
    {
    }

    // All orders, for the admin.
    public List<Order> GetAll()
    {
        using var connection = Open();
        var command = new SqlCommand(Select + NewestFirst, connection);
        return ReadList(connection, command);
    }

    // Polymorphism (overloading): only one customer's orders.
    public List<Order> GetAll(string userId)
    {
        using var connection = Open();
        var command = new SqlCommand(Select + "WHERE o.UserId = @UserId " + NewestFirst, connection);
        AddValue(command, "@UserId", userId);
        return ReadList(connection, command);
    }

    public Order? Find(int id)
    {
        using var connection = Open();
        var command = new SqlCommand(Select + "WHERE o.Id = @Id", connection);
        AddValue(command, "@Id", id);

        var orders = ReadList(connection, command);
        if (orders.Count == 0)
        {
            return null;
        }

        return orders[0];
    }

    // A transaction saves everything together, or nothing at all.
    public int Place(Order order, Address? newAddress, ShoppingCart cart)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        if (newAddress != null)
        {
            order.AddressId = InsertAddress(connection, transaction, newAddress);
        }

        int orderId = InsertOrder(connection, transaction, order);

        foreach (var item in cart.Items)
        {
            InsertItem(connection, transaction, orderId, item);
        }

        InsertPayment(connection, transaction, orderId, order.TotalAmount);
        transaction.Commit();
        return orderId;
    }

    public void UpdateStatus(Order order)
    {
        using var connection = Open();
        var command = new SqlCommand("UPDATE Orders SET Status = @Status WHERE Id = @Id", connection);
        AddValue(command, "@Status", (int)order.Status);
        AddValue(command, "@Id", order.Id);
        command.ExecuteNonQuery();

        if (order.Payment != null)
        {
            var payment = new SqlCommand(
                "UPDATE Payments SET Status = @Status, PaidAt = @PaidAt WHERE OrderId = @Id", connection);
            AddValue(payment, "@Status", (int)order.Payment.Status);
            AddValue(payment, "@PaidAt", order.Payment.PaidAt);
            AddValue(payment, "@Id", order.Id);
            payment.ExecuteNonQuery();
        }
    }

    // The database deletes the order's items and payment along with it.
    public bool Delete(int id)
    {
        using var connection = Open();
        var command = new SqlCommand("DELETE FROM Orders WHERE Id = @Id", connection);
        AddValue(command, "@Id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private static List<Order> ReadList(SqlConnection connection, SqlCommand command)
    {
        var orders = new List<Order>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                orders.Add(Read(reader));
            }
        }

        foreach (var order in orders)
        {
            LoadItems(connection, order);
        }

        return orders;
    }

    // Turns the current row into an Order.
    private static Order Read(SqlDataReader reader)
    {
        var user = new ApplicationUser();
        user.FullName = reader["FullName"] as string;
        user.Email = reader["Email"] as string;
        user.PhoneNumber = reader["PhoneNumber"] as string;

        var address = new Address();
        address.Street = (string)reader["Street"];
        address.City = (string)reader["City"];
        address.Landmark = reader["Landmark"] as string;

        var order = new Order();
        order.Id = (int)reader["Id"];
        order.UserId = (string)reader["UserId"];
        order.OrderDate = (DateTime)reader["OrderDate"];
        order.Status = (OrderStatus)(int)reader["Status"];
        order.SubTotal = (decimal)reader["SubTotal"];
        order.DeliveryFee = (decimal)reader["DeliveryFee"];
        order.TotalAmount = (decimal)reader["TotalAmount"];
        order.Notes = reader["Notes"] as string;
        order.User = user;
        order.Address = address;

        if (reader["PaymentStatus"] != DBNull.Value)
        {
            order.Payment = new Payment();
            order.Payment.Status = (PaymentStatus)(int)reader["PaymentStatus"];
        }

        return order;
    }

    private static void LoadItems(SqlConnection connection, Order order)
    {
        var command = new SqlCommand(
            "SELECT i.Id, i.Quantity, i.LineTotal, p.Name FROM OrderItems i " +
            "INNER JOIN Pizzas p ON p.Id = i.PizzaId WHERE i.OrderId = @OrderId ORDER BY i.Id", connection);
        AddValue(command, "@OrderId", order.Id);

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var pizza = new Pizza();
                pizza.Name = (string)reader["Name"];

                var item = new OrderItem();
                item.Id = (int)reader["Id"];
                item.Quantity = (int)reader["Quantity"];
                item.LineTotal = (decimal)reader["LineTotal"];
                item.Pizza = pizza;
                order.OrderItems.Add(item);
            }
        }

        foreach (var item in order.OrderItems)
        {
            LoadToppings(connection, item);
        }
    }

    private static void LoadToppings(SqlConnection connection, OrderItem item)
    {
        var command = new SqlCommand(
            "SELECT t.Name FROM OrderItemToppings ot " +
            "INNER JOIN Toppings t ON t.Id = ot.ToppingId WHERE ot.OrderItemId = @ItemId", connection);
        AddValue(command, "@ItemId", item.Id);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var topping = new Topping();
            topping.Name = (string)reader["Name"];

            var orderTopping = new OrderItemTopping();
            orderTopping.Topping = topping;
            item.OrderItemToppings.Add(orderTopping);
        }
    }

    private static int InsertAddress(SqlConnection connection, SqlTransaction transaction, Address address)
    {
        var command = new SqlCommand(
            "INSERT INTO Addresses (UserId, Street, City, State, PostalCode, Landmark, IsDefault) " +
            "OUTPUT INSERTED.Id " +
            "VALUES (@UserId, @Street, @City, @State, @PostalCode, @Landmark, @IsDefault)", connection, transaction);
        AddValue(command, "@UserId", address.UserId);
        AddText(command, "@Street", address.Street);
        AddText(command, "@City", address.City);
        AddText(command, "@State", address.State);
        AddText(command, "@PostalCode", address.PostalCode);
        AddText(command, "@Landmark", address.Landmark);
        AddValue(command, "@IsDefault", address.IsDefault);
        return (int)command.ExecuteScalar();
    }

    private static int InsertOrder(SqlConnection connection, SqlTransaction transaction, Order order)
    {
        var command = new SqlCommand(
            "INSERT INTO Orders (UserId, AddressId, OrderDate, Status, SubTotal, DeliveryFee, TotalAmount, Notes) " +
            "OUTPUT INSERTED.Id " +
            "VALUES (@UserId, @AddressId, @OrderDate, @Status, @SubTotal, @DeliveryFee, @TotalAmount, @Notes)",
            connection, transaction);
        AddValue(command, "@UserId", order.UserId);
        AddValue(command, "@AddressId", order.AddressId);
        AddValue(command, "@OrderDate", order.OrderDate);
        AddValue(command, "@Status", (int)order.Status);
        AddValue(command, "@SubTotal", order.SubTotal);
        AddValue(command, "@DeliveryFee", order.DeliveryFee);
        AddValue(command, "@TotalAmount", order.TotalAmount);
        AddText(command, "@Notes", order.Notes);
        return (int)command.ExecuteScalar();
    }

    private static void InsertItem(SqlConnection connection, SqlTransaction transaction, int orderId, CartItem item)
    {
        var command = new SqlCommand(
            "INSERT INTO OrderItems (OrderId, PizzaId, Quantity, UnitPrice, LineTotal) " +
            "OUTPUT INSERTED.Id " +
            "VALUES (@OrderId, @PizzaId, @Quantity, @UnitPrice, @LineTotal)", connection, transaction);
        AddValue(command, "@OrderId", orderId);
        AddValue(command, "@PizzaId", item.PizzaId);
        AddValue(command, "@Quantity", item.Quantity);
        AddValue(command, "@UnitPrice", item.UnitPrice);
        AddValue(command, "@LineTotal", item.LineTotal);
        int itemId = (int)command.ExecuteScalar();

        foreach (var topping in item.Toppings)
        {
            var insert = new SqlCommand(
                "INSERT INTO OrderItemToppings (OrderItemId, ToppingId, ExtraPrice) " +
                "VALUES (@OrderItemId, @ToppingId, @ExtraPrice)", connection, transaction);
            AddValue(insert, "@OrderItemId", itemId);
            AddValue(insert, "@ToppingId", topping.ToppingId);
            AddValue(insert, "@ExtraPrice", topping.ExtraPrice);
            insert.ExecuteNonQuery();
        }
    }

    private static void InsertPayment(SqlConnection connection, SqlTransaction transaction, int orderId, decimal amount)
    {
        var command = new SqlCommand(
            "INSERT INTO Payments (OrderId, Method, Status, Amount) VALUES (@OrderId, @Method, @Status, @Amount)",
            connection, transaction);
        AddValue(command, "@OrderId", orderId);
        AddValue(command, "@Method", (int)PaymentMethod.CashOnDelivery);
        AddValue(command, "@Status", (int)PaymentStatus.Pending);
        AddValue(command, "@Amount", amount);
        command.ExecuteNonQuery();
    }
}
