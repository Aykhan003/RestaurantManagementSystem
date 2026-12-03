using AutoMapper;
using Business.Dtos.OrderDtos;
using Business.Interfaces;
using DataAccess.Interfaces;
using Entity.Common.Models;
using Entity.Enums;

namespace Business.Services;

public class OrderService : IOrderService
{
    private readonly IGenericRepository<Order> _orderRepository;
    private readonly IGenericRepository<Customer> _customerRepository;
    private readonly IMapper _mapper;
    public OrderService(IGenericRepository<Order> orderRepository, IGenericRepository<Customer> customerRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllIncludingAsync(o => o.Customer);
        if (orders == null)
        {
            throw new Exception("No orders found.");
        }
        return _mapper.Map<List<OrderResponseDto>>(orders);
    }

    public async Task<OrderResponseDto> GetOrderByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid order ID.");
        }
        var order = await _orderRepository.GetByIdIncludingAsync(id, o => o.Customer);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID {id} not found.");
        }
        return _mapper.Map<OrderResponseDto>(order);
    }
    public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto createOrderDto)
    {
        if (createOrderDto == null)
        {
            throw new ArgumentNullException(nameof(createOrderDto));
        }
        var order = _mapper.Map<Order>(createOrderDto);
        if (order == null)
        {
            throw new ArgumentNullException(nameof(order));
        }
        var customerExists = await _customerRepository.ExistsAsync(order.CustomerId);
        if (!customerExists)
        {
            throw new ArgumentException($"Customer with ID {order.CustomerId} does not exist.");
        }
        if (order.TotalAmount < 0)
        {
            throw new ArgumentException("Total amount cannot be negative.");
        }
        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();
        return _mapper.Map<OrderResponseDto>(order);
    }

    public async Task<OrderResponseDto> UpdateOrderAsync(int id, UpdateOrderDto updateOrderDto)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid order ID.");
        }
        var existingOrder = await _orderRepository.GetByIdAsync(id);
        if (existingOrder == null)
        {
            throw new KeyNotFoundException($"Order with ID {id} not found.");
        }
        _mapper.Map(updateOrderDto, existingOrder);
        await _orderRepository.UpdateAsync(existingOrder);
        await _orderRepository.SaveChangesAsync();
        return _mapper.Map<OrderResponseDto>(existingOrder);
    }
    public async Task DeleteOrderAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid order ID.");
        }
        var existingOrder = await _orderRepository.GetByIdAsync(id);
        if (existingOrder == null)
        {
            throw new KeyNotFoundException($"Order with ID {id} not found.");
        }
        await _orderRepository.DeleteAsync(existingOrder);
        await _orderRepository.SaveChangesAsync();
    }
    public async Task<List<OrderResponseDto>> GetOrdersByCustomerIdAsync(int customerId)
    {
        if (customerId <= 0)
        {
            throw new ArgumentException("Invalid customer ID.");
        }
        var orders = await _orderRepository.FindAsync(o => o.CustomerId == customerId);
        return _mapper.Map<List<OrderResponseDto>>(orders);
    }
    public async Task<List<OrderResponseDto>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException("Start date cannot be later than end date.");
        }
        var orders = await _orderRepository.FindAsync(o => o.OrderDate >= startDate && o.OrderDate <= endDate);
        return _mapper.Map<List<OrderResponseDto>>(orders);
    }
    public async Task<List<OrderResponseDto>> GetOrdersByStatusAsync(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            throw new ArgumentException("Status cannot be empty.");
        }
        if (!Enum.TryParse<OrderStatus>(status, true, out var parsedStatus))
        {
            throw new ArgumentException($"Invalid order status: {status}");
        }
        var orders = await _orderRepository.FindAsync(o => o.Status == parsedStatus);
        return _mapper.Map<List<OrderResponseDto>>(orders);
    }
}
