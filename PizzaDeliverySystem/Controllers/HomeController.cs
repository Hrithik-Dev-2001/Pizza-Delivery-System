using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.Models;

namespace PizzaDeliverySystem.Controllers;

public class HomeController : BaseController
{
    private readonly IPizzaRepository _pizzas;

    public HomeController(IPizzaRepository pizzas)
    {
        _pizzas = pizzas;
    }

    public IActionResult Index()
    {
        return View(_pizzas.GetPopular());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var model = new ErrorViewModel();
        model.RequestId = HttpContext.TraceIdentifier;
        if (Activity.Current != null && Activity.Current.Id != null)
        {
            model.RequestId = Activity.Current.Id;
        }

        return View(model);
    }
}
