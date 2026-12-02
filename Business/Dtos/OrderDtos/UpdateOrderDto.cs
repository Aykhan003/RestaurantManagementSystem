using Entity.Common.Models;
using Entity.Enums;

namespace Business.Dtos.OrderDtos;

public class UpdateOrderDto
{
    public OrderStatus Status { get; set; }
}
