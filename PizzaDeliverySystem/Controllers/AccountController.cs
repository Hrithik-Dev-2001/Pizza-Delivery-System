using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PizzaDeliverySystem.Data;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.ViewModels.Account;

namespace PizzaDeliverySystem.Controllers;

public class AccountController : BaseController
{
    private const string TemporaryPassword = "Default@123";
    private const int MaxFailedLogins = 5;

    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;

    public AccountController(IUserRepository users, IPasswordService passwords)
    {
        _users = users;
        _passwords = passwords;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (IsLoggedIn())
        {
            return GoHome();
        }

        var model = new LoginViewModel();
        model.ReturnUrl = returnUrl;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = _users.FindByEmail(model.Email);
        if (user != null && user.LockoutEnd > DateTimeOffset.UtcNow)
        {
            ModelState.AddModelError(string.Empty, "This account is locked. Try again in a few minutes.");
            return View(model);
        }

        if (user == null || !_passwords.Matches(user, model.Password))
        {
            if (user != null)
            {
                CountFailedLogin(user);
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        _users.SaveLoginState(user);

        var target = "/";
        if (model.Password == TemporaryPassword)
        {
            target = Url.Action(nameof(ChangePassword))!;
        }
        else if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            target = model.ReturnUrl;
        }

        // SignIn writes the login cookie and then goes to RedirectUri.
        var properties = new AuthenticationProperties();
        properties.IsPersistent = model.RememberMe;
        properties.RedirectUri = target;
        return SignIn(CreatePrincipal(user), properties, CookieAuthenticationDefaults.AuthenticationScheme);
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (IsLoggedIn())
        {
            return GoHome();
        }

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        if (_users.FindByEmail(email) != null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
            return View(model);
        }

        var user = new ApplicationUser();
        user.Email = email;
        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber.Trim();
        _passwords.SetPassword(user, model.Password);
        _users.Add(user, AppRoles.Customer);

        ShowSuccess("Account created. Please log in.");
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = _users.FindByEmail(model.Email);

        // One message for every failure, so it does not reveal which emails exist.
        if (user == null || user.PhoneNumber != model.PhoneNumber.Trim())
        {
            ModelState.AddModelError(string.Empty, "Those details do not match any account.");
            return View(model);
        }

        _passwords.SetPassword(user, TemporaryPassword);
        _users.SaveLoginState(user);

        ShowSuccess($"Your password is now {TemporaryPassword}. Log in and set a new one.");
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        if (!_passwords.Matches(CurrentUser(), TemporaryPassword))
        {
            return GoHome();
        }

        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult ChangePassword(ChangePasswordViewModel model)
    {
        var user = CurrentUser();
        if (!_passwords.Matches(user, TemporaryPassword))
        {
            return GoHome();
        }

        if (model.Password == TemporaryPassword)
        {
            ModelState.AddModelError(nameof(model.Password), "Choose a password other than the temporary one.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _passwords.SetPassword(user, model.Password);
        _users.SavePassword(user);

        ShowSuccess("Your password has been changed.");
        return GoHome();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        var properties = new AuthenticationProperties();
        properties.RedirectUri = "/";
        return SignOut(properties, CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private IActionResult GoHome()
    {
        return RedirectToAction("Index", "Home");
    }

    private ApplicationUser CurrentUser()
    {
        return _users.FindById(UserId)!;
    }

    // Locks the account for 5 minutes after too many wrong passwords.
    private void CountFailedLogin(ApplicationUser user)
    {
        user.AccessFailedCount++;
        if (user.AccessFailedCount >= MaxFailedLogins)
        {
            user.LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(5);
            user.AccessFailedCount = 0;
        }

        _users.SaveLoginState(user);
    }

    // The "claims" are the facts about the user that are kept in the login cookie.
    private ClaimsPrincipal CreatePrincipal(ApplicationUser user)
    {
        var name = user.Email!;
        if (user.FullName != null)
        {
            name = user.FullName;
        }

        var claims = new List<Claim>();
        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
        claims.Add(new Claim(ClaimTypes.Name, name));

        foreach (var role in _users.GetRoles(user.Id))
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}
