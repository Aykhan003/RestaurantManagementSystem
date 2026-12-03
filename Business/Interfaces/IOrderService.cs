using Business.Dtos.OrderDtos;

namespace Business.Interfaces;

public interface IOrderService
{
    Task<List<OrderResponseDto>> GetAllOrdersAsync();
    Task<OrderResponseDto> GetOrderByIdAsync(int id);
    Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto createOrderDto);
    Task<OrderResponseDto> UpdateOrderAsync(int id, UpdateOrderDto updateOrderDto);
    Task<bool> DeleteOrderAsync(int id);
    Task<List<OrderResponseDto>> GetOrdersByCustomerIdAsync(int customerId);
    Task<List<OrderResponseDto>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<List<OrderResponseDto>> GetOrdersByStatusAsync(string status);

}
