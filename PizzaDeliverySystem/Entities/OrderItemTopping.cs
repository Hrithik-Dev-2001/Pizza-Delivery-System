using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaDeliverySystem.Entities;

public class OrderItemTopping
{
    public int OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; } = null!;

    public int ToppingId { get; set; }
    public Topping Topping { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ExtraPrice { get; set; }
}
