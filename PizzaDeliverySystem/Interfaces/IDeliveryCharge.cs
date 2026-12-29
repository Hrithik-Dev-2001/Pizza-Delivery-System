namespace PizzaDeliverySystem.Interfaces;

// Abstraction: every delivery charge can tell its fee.
public interface IDeliveryCharge
{
    decimal GetFee();
}
