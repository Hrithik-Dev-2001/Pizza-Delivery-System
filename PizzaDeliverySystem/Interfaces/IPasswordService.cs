using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: set or check a password without knowing how hashing works.
public interface IPasswordService
{
    void SetPassword(ApplicationUser user, string password);
    bool Matches(ApplicationUser user, string password);
}
