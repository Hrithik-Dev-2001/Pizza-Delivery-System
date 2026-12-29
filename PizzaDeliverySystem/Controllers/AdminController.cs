using Microsoft.AspNetCore.Authorization;
using PizzaDeliverySystem.Data;

namespace PizzaDeliverySystem.Controllers;

// Inheritance: every Admin controller is locked to admins just by inheriting this.
[Authorize(Roles = AppRoles.Admin)]
public abstract class AdminController : BaseController
{
}
