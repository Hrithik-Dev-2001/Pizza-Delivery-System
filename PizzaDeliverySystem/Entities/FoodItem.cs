using PizzaDeliverySystem.Helpers;

namespace PizzaDeliverySystem.Entities;

// Inheritance: Pizza and Topping share what every food has.
// Abstraction: this class is never created on its own.
public abstract class FoodItem : BaseEntity
{
    public bool IsAvailable { get; set; } = true;

    // Abstraction: each food must say what its price is.
    public abstract decimal GetPrice();

    // Polymorphism: a child class can change how its price is shown.
    public virtual string GetPriceLabel()
    {
        return CurrencyHelper.ToPkr(GetPrice());
    }

    // Polymorphism: a child class can use a different word for "not available".
    public virtual string GetAvailabilityText()
    {
        if (IsAvailable)
        {
            return "Yes";
        }

        return "No";
    }
}
