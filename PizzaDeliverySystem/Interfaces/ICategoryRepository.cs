using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: what can be done with categories, with the SQL hidden.
public interface ICategoryRepository
{
    List<Category> GetAll();
    List<Category> GetActive();
    Category? Find(int id);
    int Add(Category category);
    bool Update(Category category);
    void Delete(int id);
    bool HasPizzas(int id);
    Dictionary<int, int> GetPizzaCounts();
}
