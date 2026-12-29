using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: what can be done with users, with the SQL hidden.
public interface IUserRepository
{
    ApplicationUser? FindByEmail(string email);
    ApplicationUser? FindById(string id);
    bool Exists(string email);
    void Add(ApplicationUser user, string role);
    void SaveLoginState(ApplicationUser user);
    void SavePassword(ApplicationUser user);
    List<string> GetRoles(string userId);
    void AddRoleIfMissing(string role);
}
