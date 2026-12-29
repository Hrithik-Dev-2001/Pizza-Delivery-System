using Microsoft.AspNetCore.Identity;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Services;

public class PasswordService : IPasswordService
{
    // Encapsulation: the hashing tool is hidden inside this class.
    private readonly IPasswordHasher<ApplicationUser> _hasher;

    public PasswordService(IPasswordHasher<ApplicationUser> hasher)
    {
        _hasher = hasher;
    }

    // Passwords are never stored as plain text, only as a hash.
    public void SetPassword(ApplicationUser user, string password)
    {
        user.PasswordHash = _hasher.HashPassword(user, password);
    }

    public bool Matches(ApplicationUser user, string password)
    {
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash!, password);
        return result != PasswordVerificationResult.Failed;
    }
}
