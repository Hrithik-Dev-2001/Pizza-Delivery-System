using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: what can be done with pizzas, with the SQL hidden.
public interface IPizzaRepository
{
    List<Pizza> GetAll();
    List<Pizza> GetPopular();
    List<Pizza> Search(int? categoryId, string? search);
    Pizza? Find(int id);
    void Add(Pizza pizza);
    void Update(Pizza pizza);
    bool ToggleAvailability(int id);
    void Delete(int id);
    bool IsOrdered(int id);
}
