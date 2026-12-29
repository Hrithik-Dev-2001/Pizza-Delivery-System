using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Controllers;

public class AdminToppingsController : AdminController
{
    private readonly IToppingRepository _toppings;

    public AdminToppingsController(IToppingRepository toppings)
    {
        _toppings = toppings;
    }

    // READ
    public IActionResult Index()
    {
        return View(_toppings.GetAll());
    }

    // CREATE
    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new Topping());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,ExtraPrice,IsAvailable")] Topping topping)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", topping);
        }

        _toppings.Add(topping);
        ShowSuccess($"{topping.Name} added.");
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var topping = _toppings.Find(id);
        if (topping == null)
        {
            return NotFound();
        }

        return View("Form", topping);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Id,Name,ExtraPrice,IsAvailable")] Topping topping)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", topping);
        }

        topping.Id = id;
        if (!_toppings.Update(topping))
        {
            return NotFound();
        }

        ShowSuccess($"{topping.Name} saved.");
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (_toppings.IsOrdered(id))
        {
            ShowError("This topping is part of an order. Edit it and untick Available instead.");
            return RedirectToAction(nameof(Index));
        }

        _toppings.Delete(id);
        ShowSuccess("Topping deleted.");
        return RedirectToAction(nameof(Index));
    }
}
