using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Models.Cart;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: what can be done with orders, with the SQL hidden.
public interface IOrderRepository
{
    // Polymorphism (overloading): same name, with or without a user.
    List<Order> GetAll();
    List<Order> GetAll(string userId);

    Order? Find(int id);
    int Place(Order order, Address? newAddress, ShoppingCart cart);
    void UpdateStatus(Order order);
    bool Delete(int id);
}
