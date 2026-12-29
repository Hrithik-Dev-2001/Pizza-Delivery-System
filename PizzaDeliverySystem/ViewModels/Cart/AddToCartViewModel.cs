using System.ComponentModel.DataAnnotations;

namespace PizzaDeliverySystem.ViewModels.Cart;

public class AddToCartViewModel
{
    [Required]
    public int PizzaId { get; set; }

    [Range(1, 20)]
    public int Quantity { get; set; } = 1;

    public List<int> ToppingIds { get; set; } = new();
}

public class UpdateCartItemViewModel
{
    [Required]
    public string ItemKey { get; set; } = string.Empty;

    [Range(1, 20)]
    public int Quantity { get; set; } = 1;
}
