using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.Models.Cart;
using PizzaDeliverySystem.ViewModels.Checkout;

namespace PizzaDeliverySystem.Controllers;

[Authorize]
public class CheckoutController : BaseController
{
    private readonly ICartService _cartService;
    private readonly IAddressRepository _addresses;
    private readonly IOrderRepository _orders;
    private readonly IPizzaRepository _pizzas;
    private readonly IToppingRepository _toppings;

    public CheckoutController(ICartService cartService, IAddressRepository addresses, IOrderRepository orders,IPizzaRepository pizzas, IToppingRepository toppings)
    {
        _cartService = cartService;
        _addresses = addresses;
        _orders = orders;
        _pizzas = pizzas;
        _toppings = toppings;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var cart = _cartService.GetCart();

        if (cart.Items.Count == 0)
        {
            return EmptyCart();
        }

        var model = new CheckoutViewModel();
        model.Cart = cart;
        model.SavedAddresses = _addresses.GetAll(UserId);
        if (model.SavedAddresses.Count > 0)
        {
            model.SelectedAddressId = model.SavedAddresses[0].Id;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PlaceOrder(CheckoutViewModel model)
    {
        var cart = _cartService.GetCart();
        if (cart.Items.Count == 0)
        {
            return EmptyCart();
        }

        var problem = FindUnavailableItem(cart);
        if (problem != null)
        {
            ShowError($"{problem} is no longer available. Please remove it from your cart.");

            return RedirectToAction("Index", "Cart");
        }

        model.Cart = cart;

        model.SavedAddresses = _addresses.GetAll(UserId);

        bool hasStreet = !string.IsNullOrWhiteSpace(model.NewStreet);

        bool hasCity = !string.IsNullOrWhiteSpace(model.NewCity);

        if (hasStreet != hasCity)
        {
            ModelState.AddModelError(string.Empty, "A new address needs both a street and a city.");
        }

        if (!hasStreet && !hasCity && !IsSavedAddress(model))
        {
            ModelState.AddModelError(string.Empty, "Please select a saved address or enter a new delivery address.");
        }

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var order = new Order();

        order.UserId = UserId;

        order.SubTotal = model.SubTotal;

        order.DeliveryFee = model.DeliveryFee;

        order.TotalAmount = model.TotalAmount;

        order.Notes = model.Notes;

        Address? newAddress = null;
        if (hasStreet)
        {
            newAddress = CreateAddress(model);
        }
        else
        {
            order.AddressId = model.SelectedAddressId!.Value;
        }

        int orderId = _orders.Place(order, newAddress, cart);

        _cartService.ClearCart();

        ShowSuccess($"Order #{orderId} placed successfully. Pay with Cash on Delivery.");

        return RedirectToAction(nameof(Confirmation), new { id = orderId });
    }

    [HttpGet]
    public IActionResult Confirmation(int id)
    {
        var order = _orders.Find(id);
        if (order == null || order.UserId != UserId)
        {
            return NotFound();
        }

        return View(order);
    }

    private IActionResult EmptyCart()
    {
        ShowError("Your cart is empty.");

        return RedirectToAction("Index", "Cart");
    }

    private static bool IsSavedAddress(CheckoutViewModel model)
    {
        foreach (var address in model.SavedAddresses)
        {
            if (address.Id == model.SelectedAddressId)
            {
                return true;
            }
        }

        return false;
    }

    private Address CreateAddress(CheckoutViewModel model)
    {
        var address = new Address();
        address.UserId = UserId;
        address.Street = model.NewStreet!;
        address.City = model.NewCity!;
        address.State = model.NewState;
        address.PostalCode = model.NewPostalCode;
        address.Landmark = model.NewLandmark;
        address.IsDefault = model.SavedAddresses.Count == 0;
        return address;
    }

    // Returns the name of a pizza or topping that was removed after it went into the cart.
    private string? FindUnavailableItem(ShoppingCart cart)
    {
        foreach (var item in cart.Items)
        {
            if (!CanBeOrdered(_pizzas.Find(item.PizzaId)))
            {
                return item.PizzaName;
            }

            foreach (var topping in item.Toppings)
            {
                if (!CanBeOrdered(_toppings.Find(topping.ToppingId)))
                {
                    return topping.Name;
                }
            }
        }

        return null;
    }

    // Polymorphism: a Pizza or a Topping can both be passed in as a FoodItem.
    private static bool CanBeOrdered(FoodItem? food)
    {
        return food != null && food.IsAvailable;
    }
}
