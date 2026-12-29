using System.Text.Json;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.Models.Cart;

namespace PizzaDeliverySystem.Services;

// Keeps the cart in the session.
public class CartService : ICartService
{
    private const string CartSessionKey = "PizzaCart";

    // Encapsulation: only this class knows how the session is reached.
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public ShoppingCart GetCart()
    {
        var json = GetSession().GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json))
        {
            return new ShoppingCart();
        }

        var cart = JsonSerializer.Deserialize<ShoppingCart>(json);
        if (cart == null)
        {
            return new ShoppingCart();
        }

        return cart;
    }

    public void SaveCart(ShoppingCart cart)
    {
        GetSession().SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }

    public void ClearCart()
    {
        GetSession().Remove(CartSessionKey);
    }

    public int GetItemCount()
    {
        return GetCart().ItemCount;
    }

    private ISession GetSession()
    {
        return _httpContextAccessor.HttpContext!.Session;
    }
}
