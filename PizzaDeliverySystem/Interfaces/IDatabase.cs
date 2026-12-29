using Microsoft.Data.SqlClient;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: callers ask for an open connection, not how it is made.
public interface IDatabase
{
    SqlConnection Open();
}
