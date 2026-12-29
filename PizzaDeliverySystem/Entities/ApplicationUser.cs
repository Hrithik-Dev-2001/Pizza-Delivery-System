using Microsoft.AspNetCore.Identity;

namespace PizzaDeliverySystem.Entities;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    // Encapsulation: the class decides what name to show.
    public string? GetDisplayName()
    {
        if (FullName == null)
        {
            return Email;
        }

        return FullName;
    }
}
