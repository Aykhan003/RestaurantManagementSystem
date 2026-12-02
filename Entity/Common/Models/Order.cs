using Entity.Enums;

namespace Entity.Common.Models;

public class Order : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
