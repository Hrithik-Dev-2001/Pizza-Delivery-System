using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Models;

// Picks the right kind of delivery charge for an order.
public static class DeliveryCharge
{
    public const decimal FreeFrom = 3000m;

    public static IDeliveryCharge For(decimal subTotal)
    {
        if (subTotal >= FreeFrom)
        {
            return new FreeDelivery();
        }

        return new StandardDelivery();
    }
}

// Polymorphism: both classes have GetFee(), but each answers differently.
public class StandardDelivery : IDeliveryCharge
{
    public decimal GetFee()
    {
        return 150m;
    }
}

public class FreeDelivery : IDeliveryCharge
{
    public decimal GetFee()
    {
        return 0m;
    }
}
