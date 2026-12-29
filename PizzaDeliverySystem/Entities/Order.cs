using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaDeliverySystem.Entities;

// Inheritance: Order gets Id from BaseEntity.
public class Order : BaseEntity
{
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int AddressId { get; set; }
    public Address Address { get; set; } = null!;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DeliveryFee { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public Payment? Payment { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // For example "2 x Margherita, 1 x BBQ Chicken".
    public string ItemSummary
    {
        get
        {
            var lines = new List<string>();
            foreach (var item in OrderItems)
            {
                lines.Add($"{item.Quantity} x {item.Pizza.Name}");
            }

            return string.Join(", ", lines);
        }
    }

    // Cash on delivery: the payment counts as received once the order is delivered.
    public void ChangeStatus(OrderStatus status)
    {
        Status = status;

        if (Payment == null)
        {
            return;
        }

        if (status == OrderStatus.Delivered)
        {
            Payment.Status = PaymentStatus.Paid;
            Payment.PaidAt = DateTime.UtcNow;
        }
        else
        {
            Payment.Status = PaymentStatus.Pending;
            Payment.PaidAt = null;
        }
    }
}
