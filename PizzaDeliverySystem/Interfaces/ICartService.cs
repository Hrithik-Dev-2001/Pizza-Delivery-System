using PizzaDeliverySystem.Models.Cart;

namespace PizzaDeliverySystem.Interfaces;

// Abstraction: controllers use the cart without knowing it lives in the session.
public interface ICartService
{
    ShoppingCart GetCart();
    void SaveCart(ShoppingCart cart);
    void ClearCart();
    int GetItemCount();
}
