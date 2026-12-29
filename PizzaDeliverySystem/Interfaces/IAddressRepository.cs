using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: what can be done with addresses, with the SQL hidden.
public interface IAddressRepository
{
    List<Address> GetAll(string userId);
    Address? Find(int id, string userId);
    void Add(Address address);
    bool Update(Address address);
    bool Delete(int id, string userId);
    bool IsUsed(int id, string userId);
}
