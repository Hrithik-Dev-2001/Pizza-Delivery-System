using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.Models.Cart;
using PizzaDeliverySystem.ViewModels.Cart;

namespace PizzaDeliverySystem.Controllers;

public class CartController : BaseController
{
    private readonly ICartService _cartService;
    private readonly IPizzaRepository _pizzas;
    private readonly IToppingRepository _toppings;

    public CartController(ICartService cartService, IPizzaRepository pizzas, IToppingRepository toppings)
    {
        _cartService = cartService;
        _pizzas = pizzas;
        _toppings = toppings;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_cartService.GetCart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(AddToCartViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Details", "Menu", new { id = model.PizzaId });
        }

        var pizza = _pizzas.Find(model.PizzaId);

        if (pizza == null || !pizza.IsAvailable)
        {
            ShowError("Pizza not found or unavailable.");

            return RedirectToAction("Index", "Menu");
        }

        // Names and prices come from the database, never from the browser.
        var item = new CartItem();
        item.PizzaId = pizza.Id;
        item.PizzaName = pizza.Name;
        item.ImageUrl = pizza.ImageUrl;
        item.UnitPrice = pizza.GetPrice();
        item.Quantity = model.Quantity;

        foreach (var topping in _toppings.GetAvailable())
        {
            if (model.ToppingIds.Contains(topping.Id))
            {
                var cartTopping = new CartTopping();
                cartTopping.ToppingId = topping.Id;
                cartTopping.Name = topping.Name;
                cartTopping.ExtraPrice = topping.GetPrice();
                item.Toppings.Add(cartTopping);
            }
        }

        var cart = _cartService.GetCart();
        cart.Add(item);
        _cartService.SaveCart(cart);

        ShowSuccess($"{pizza.Name} added to cart.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(UpdateCartItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowError($"Quantity must be between 1 and {CartItem.MaxQuantity}.");
            return RedirectToAction(nameof(Index));
        }

        var cart = _cartService.GetCart();
        if (cart.Update(model.ItemKey, model.Quantity))
        {
            _cartService.SaveCart(cart);
            ShowSuccess("Cart updated.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(string itemKey)
    {
        var cart = _cartService.GetCart();
        cart.Remove(itemKey);
        _cartService.SaveCart(cart);
        ShowSuccess("Item removed from cart.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        _cartService.ClearCart();
        ShowSuccess("Cart cleared.");
        return RedirectToAction(nameof(Index));
    }
}
