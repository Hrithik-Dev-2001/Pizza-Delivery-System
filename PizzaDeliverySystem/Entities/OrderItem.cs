using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaDeliverySystem.Entities;

// Inheritance: OrderItem gets Id from BaseEntity.
public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int PizzaId { get; set; }
    public Pizza Pizza { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }

    public ICollection<OrderItemTopping> OrderItemToppings { get; set; } = new List<OrderItemTopping>();

    public string ToppingNames
    {
        get
        {
            var names = new List<string>();
            foreach (var orderTopping in OrderItemToppings)
            {
                names.Add(orderTopping.Topping.Name);
            }

            return string.Join(", ", names);
        }
    }
}
