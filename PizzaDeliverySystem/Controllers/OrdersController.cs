using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Controllers;

[Authorize]
public class OrdersController : BaseController
{
    private readonly IOrderRepository _orders;

    public OrdersController(IOrderRepository orders)
    {
        _orders = orders;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_orders.GetAll(UserId));
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var order = _orders.Find(id);

        // Customers can only open their own orders.
        if (order == null || order.UserId != UserId)
        {
            return NotFound();
        }

        return View(order);
    }
}
