using System.ComponentModel.DataAnnotations;

namespace PizzaDeliverySystem.Entities;

// Inheritance: Category gets Id from BaseEntity.
public class Category : BaseEntity
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Pizza> Pizzas { get; set; } = new List<Pizza>();
}
