using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaDeliverySystem.Entities;

// Inheritance: Pizza is a FoodItem.
public class Pizza : FoodItem
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // Encapsulation: the class decides which picture to show.
    public string GetImage()
    {
        if (ImageUrl == null)
        {
            return "/images/pizzas/default.jpg";
        }

        return ImageUrl;
    }

    // Polymorphism: a pizza that is not available is called "Hidden".
    public override string GetAvailabilityText()
    {
        if (IsAvailable)
        {
            return "Yes";
        }

        return "Hidden";
    }

    // Polymorphism: a pizza's price is its Price.
    public override decimal GetPrice()
    {
        return Price;
    }
}
