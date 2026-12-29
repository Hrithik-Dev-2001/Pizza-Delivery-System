using System.ComponentModel.DataAnnotations;

namespace PizzaDeliverySystem.ViewModels.Account;

public class AddressViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [StringLength(50)]
    public string? State { get; set; }

    [StringLength(20)]
    [Display(Name = "Postal Code")]
    public string? PostalCode { get; set; }

    [StringLength(100)]
    public string? Landmark { get; set; }
}
