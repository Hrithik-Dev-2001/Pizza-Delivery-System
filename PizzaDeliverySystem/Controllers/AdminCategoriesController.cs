using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Controllers;

public class AdminCategoriesController : AdminController
{
    private readonly ICategoryRepository _categories;

    public AdminCategoriesController(ICategoryRepository categories)
    {
        _categories = categories;
    }

    // READ
    public IActionResult Index()
    {
        ViewBag.PizzaCounts = _categories.GetPizzaCounts();
        return View(_categories.GetAll());
    }

    // CREATE
    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new Category());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Description")] Category category)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", category);
        }

        _categories.Add(category);
        ShowSuccess($"{category.Name} added.");
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var category = _categories.Find(id);
        if (category == null)
        {
            return NotFound();
        }

        return View("Form", category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Id,Name,Description")] Category category)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", category);
        }

        category.Id = id;
        if (!_categories.Update(category))
        {
            return NotFound();
        }

        ShowSuccess($"{category.Name} saved.");
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (_categories.HasPizzas(id))
        {
            ShowError("This category still has pizzas. Move or delete them first.");

            return RedirectToAction(nameof(Index));
        }

        _categories.Delete(id);
        ShowSuccess("Category deleted.");
        return RedirectToAction(nameof(Index));
    }
}
