using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Models;
using PizzaDeliverySystem.Models.Cart;

namespace PizzaDeliverySystem.ViewModels.Checkout;

public class CheckoutViewModel
{
    [ValidateNever]
    public ShoppingCart Cart { get; set; } = new();

    [ValidateNever]
    public List<Address> SavedAddresses { get; set; } = new();

    public int? SelectedAddressId { get; set; }

    [StringLength(200)]
    [Display(Name = "Street Address")]
    public string? NewStreet { get; set; }

    [StringLength(100)]
    [Display(Name = "City")]
    public string? NewCity { get; set; }

    [StringLength(50)]
    [Display(Name = "State / Province")]
    public string? NewState { get; set; }

    [StringLength(20)]
    [Display(Name = "Postal Code")]
    public string? NewPostalCode { get; set; }

    [StringLength(100)]
    [Display(Name = "Landmark")]
    public string? NewLandmark { get; set; }

    [StringLength(500)]
    [Display(Name = "Order Notes")]
    public string? Notes { get; set; }

    public decimal SubTotal
    {
        get { return Cart.SubTotal; }
    }

    public decimal DeliveryFee
    {
        get { return DeliveryCharge.For(SubTotal).GetFee(); }
    }

    public decimal TotalAmount
    {
        get { return SubTotal + DeliveryFee; }
    }
}
