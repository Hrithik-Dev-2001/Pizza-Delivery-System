using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.ViewModels.Menu;

namespace PizzaDeliverySystem.Controllers;

public class MenuController : BaseController
{
    private readonly IPizzaRepository _pizzas;
    private readonly ICategoryRepository _categories;
    private readonly IToppingRepository _toppings;

    public MenuController(IPizzaRepository pizzas, ICategoryRepository categories, IToppingRepository toppings)
    {
        _pizzas = pizzas;
        _categories = categories;
        _toppings = toppings;
    }

    [HttpGet]
    public IActionResult Index(int? categoryId, string? search)
    {
        var model = new MenuIndexViewModel();
        model.SelectedCategoryId = categoryId;
        model.Search = search;
        model.Categories = _categories.GetActive();
        model.Pizzas = _pizzas.Search(categoryId, search);
        return View(model);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var pizza = _pizzas.Find(id);
        if (pizza == null || !pizza.IsAvailable)
        {
            return NotFound();
        }

        var model = new PizzaDetailsViewModel();
        model.Pizza = pizza;
        model.AvailableToppings = _toppings.GetAvailable();
        return View(model);
    }
}
