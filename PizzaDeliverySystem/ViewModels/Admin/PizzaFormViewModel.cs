using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PizzaDeliverySystem.ViewModels.Admin;

public class PizzaFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Pizza image")]
    public IFormFile? Image { get; set; }

    // The picture already saved for this pizza, shown on the edit page.
    [ValidateNever]
    public string? CurrentImageUrl { get; set; }

    [Range(1, 100000)]
    [Display(Name = "Price (PKR)")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Available on the menu")]
    public bool IsAvailable { get; set; } = true;

    [ValidateNever]
    public List<SelectListItem> Categories { get; set; } = new();
}
