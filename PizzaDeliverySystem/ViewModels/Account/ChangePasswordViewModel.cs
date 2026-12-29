using System.ComponentModel.DataAnnotations;
using PizzaDeliverySystem.Helpers;

namespace PizzaDeliverySystem.ViewModels.Account;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Password is required.")]
    [RegularExpression(ValidationPatterns.Password, ErrorMessage = ValidationPatterns.PasswordError)]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
