using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaDeliverySystem.Entities;

// Inheritance: Topping is a FoodItem.
public class Topping : FoodItem
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 10000)]
    [Display(Name = "Extra price (PKR)")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal ExtraPrice { get; set; }

    public ICollection<OrderItemTopping> OrderItemToppings { get; set; } = new List<OrderItemTopping>();

    // Polymorphism: a topping's price is its ExtraPrice.
    public override decimal GetPrice()
    {
        return ExtraPrice;
    }

    // Polymorphism: toppings are added on top, so they show a "+".
    public override string GetPriceLabel()
    {
        return "+" + base.GetPriceLabel();
    }
}
