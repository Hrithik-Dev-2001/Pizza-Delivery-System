using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Controllers;

public class AdminOrdersController : AdminController
{
    private readonly IOrderRepository _orders;

    public AdminOrdersController(IOrderRepository orders)
    {
        _orders = orders;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_orders.GetAll()); // latest order on top
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var order = _orders.Find(id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateStatus(int id, OrderStatus status)
    {
        var order = _orders.Find(id);
        if (order == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid || !Enum.IsDefined(status))
        {
            ShowError("Unknown order status.");
            return RedirectToAction(nameof(Details), new { id });
        }

        // The Order class decides what a new status means for the payment.
        order.ChangeStatus(status);
        _orders.UpdateStatus(order);

        ShowSuccess($"Order #{id} is now {status}.");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!_orders.Delete(id))
        {
            return NotFound();
        }

        ShowSuccess($"Order #{id} deleted.");

        return RedirectToAction(nameof(Index));
    }
}
