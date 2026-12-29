using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaDeliverySystem.Entities;

// Inheritance: Payment gets Id from BaseEntity.
public class Payment : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public PaymentMethod Method { get; set; } = PaymentMethod.CashOnDelivery;

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime? PaidAt { get; set; }

    [MaxLength(100)]
    public string? TransactionId { get; set; }
}
