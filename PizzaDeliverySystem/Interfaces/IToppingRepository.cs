using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: what can be done with toppings, with the SQL hidden.
public interface IToppingRepository
{
    List<Topping> GetAll();
    List<Topping> GetAvailable();
    Topping? Find(int id);
    void Add(Topping topping);
    bool Update(Topping topping);
    void Delete(int id);
    bool IsOrdered(int id);
}
