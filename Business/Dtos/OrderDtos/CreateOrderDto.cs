using Entity.Common.Models;
using Entity.Enums;

namespace Business.Dtos.OrderDtos;

public class CreateOrderDto
{
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
}
