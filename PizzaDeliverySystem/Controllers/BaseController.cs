using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace PizzaDeliverySystem.Controllers;

// Inheritance: all controllers get these shared helpers.
public abstract class BaseController : Controller
{
    // The Id of the logged in user.
    protected string UserId
    {
        get { return User.FindFirstValue(ClaimTypes.NameIdentifier)!; }
    }

    protected bool IsLoggedIn()
    {
        return User.Identity != null && User.Identity.IsAuthenticated;
    }

    // These messages appear at the top of the next page.
    protected void ShowSuccess(string message)
    {
        TempData["Success"] = message;
    }

    protected void ShowError(string message)
    {
        TempData["Error"] = message;
    }
}
