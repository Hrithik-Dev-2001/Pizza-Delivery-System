using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Data;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.ViewModels.Account;

namespace PizzaDeliverySystem.Controllers;

[Authorize(Roles = AppRoles.Customer)]
public class AddressesController : BaseController
{
    private readonly IAddressRepository _addresses;

    public AddressesController(IAddressRepository addresses)
    {
        _addresses = addresses;
    }

    // READ
    public IActionResult Index()
    {
        return View(_addresses.GetAll(UserId));
    }

    // CREATE
    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new AddressViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AddressViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        _addresses.Add(ToAddress(model));
        ShowSuccess("Address added.");
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (_addresses.IsUsed(id, UserId))
        {
            return Refuse();
        }

        var address = _addresses.Find(id, UserId);
        if (address == null)
        {
            return NotFound();
        }

        var model = new AddressViewModel();
        model.Id = address.Id;
        model.Street = address.Street;
        model.City = address.City;
        model.State = address.State;
        model.PostalCode = address.PostalCode;
        model.Landmark = address.Landmark;
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, AddressViewModel model)
    {
        if (_addresses.IsUsed(id, UserId))
        {
            return Refuse();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var address = ToAddress(model);
        address.Id = id;
        if (!_addresses.Update(address))
        {
            return NotFound();
        }

        ShowSuccess("Address saved.");
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (_addresses.IsUsed(id, UserId))
        {
            return Refuse();
        }

        if (!_addresses.Delete(id, UserId))
        {
            return NotFound();
        }

        ShowSuccess("Address deleted.");
        return RedirectToAction(nameof(Index));
    }

    // Copies the form fields into an Address owned by the logged in user.
    private Address ToAddress(AddressViewModel model)
    {
        var address = new Address();
        address.UserId = UserId;
        address.Street = model.Street;
        address.City = model.City;
        address.State = model.State;
        address.PostalCode = model.PostalCode;
        address.Landmark = model.Landmark;
        return address;
    }

    // Changing a used address would also change where past orders were delivered.
    private IActionResult Refuse()
    {
        ShowError("This address belongs to an order, so it cannot be changed. Add a new one instead.");
        return RedirectToAction(nameof(Index));
    }
}
