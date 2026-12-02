using Entity.Common.Models;
using Entity.Enums;

namespace Business.Dtos.OrderDtos;

public class OrderResponseDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
}
