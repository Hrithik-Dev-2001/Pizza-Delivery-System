using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.ViewModels.Admin;

namespace PizzaDeliverySystem.Controllers;

public class AdminPizzasController : AdminController
{
    private readonly IPizzaRepository _pizzas;
    private readonly ICategoryRepository _categories;
    private readonly IImageService _images;

    public AdminPizzasController(IPizzaRepository pizzas, ICategoryRepository categories, IImageService images)
    {
        _pizzas = pizzas;
        _categories = categories;
        _images = images;
    }

    // READ
    [HttpGet]
    public IActionResult Index()
    {
        return View(_pizzas.GetAll());
    }

    // CREATE
    [HttpGet]
    public IActionResult Create()
    {
        return ShowForm(new PizzaFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PizzaFormViewModel model)
    {
        CheckImage(model.Image);
        if (!ModelState.IsValid)
        {
            return ShowForm(model);
        }

        var pizza = ToPizza(model);
        if (model.Image != null)
        {
            pizza.ImageUrl = _images.Save(model.Image);
        }

        _pizzas.Add(pizza);
        ShowSuccess($"{model.Name} added.");
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var pizza = _pizzas.Find(id);
        if (pizza == null)
        {
            return NotFound();
        }

        var model = new PizzaFormViewModel();
        model.Id = pizza.Id;
        model.Name = pizza.Name;
        model.Description = pizza.Description;
        model.CurrentImageUrl = pizza.ImageUrl;
        model.Price = pizza.Price;
        model.CategoryId = pizza.CategoryId;
        model.IsAvailable = pizza.IsAvailable;
        return ShowForm(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, PizzaFormViewModel model)
    {
        var oldPizza = _pizzas.Find(id);
        if (oldPizza == null)
        {
            return NotFound();
        }

        CheckImage(model.Image);
        if (!ModelState.IsValid)
        {
            model.CurrentImageUrl = oldPizza.ImageUrl;
            return ShowForm(model);
        }

        var pizza = ToPizza(model);
        pizza.Id = id;
        pizza.ImageUrl = oldPizza.ImageUrl;
        if (model.Image != null)
        {
            pizza.ImageUrl = _images.Save(model.Image);
        }

        _pizzas.Update(pizza);
        ShowSuccess($"{model.Name} saved.");
        return RedirectToAction(nameof(Index));
    }

    // Hiding keeps the pizza in the database but takes it off the menu.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleAvailability(int id)
    {
        if (!_pizzas.ToggleAvailability(id))
        {
            return NotFound();
        }

        ShowSuccess("Menu updated.");
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (_pizzas.IsOrdered(id))
        {
            ShowError("This pizza is part of an order, so it cannot be deleted. Hide it instead.");
            return RedirectToAction(nameof(Index));
        }

        _pizzas.Delete(id);
        ShowSuccess("Pizza deleted.");
        return RedirectToAction(nameof(Index));
    }

    // Fills the category drop-down, then shows the form.
    private IActionResult ShowForm(PizzaFormViewModel model)
    {
        foreach (var category in _categories.GetAll())
        {
            model.Categories.Add(new SelectListItem(category.Name, category.Id.ToString()));
        }

        return View("Form", model);
    }

    private void CheckImage(IFormFile? image)
    {
        if (image != null && !_images.IsValid(image))
        {
            ModelState.AddModelError(nameof(PizzaFormViewModel.Image),"Choose an image file (not a PDF or document) up to 5 MB.");
        }
    }

    // Copies the form fields into a Pizza.
    private static Pizza ToPizza(PizzaFormViewModel model)
    {
        var pizza = new Pizza();
        pizza.Name = model.Name;
        pizza.Description = model.Description;
        pizza.Price = model.Price;
        pizza.CategoryId = model.CategoryId;
        pizza.IsAvailable = model.IsAvailable;
        return pizza;
    }
}
