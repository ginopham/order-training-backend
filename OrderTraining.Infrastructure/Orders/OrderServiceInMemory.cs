
using OrderTraining.Application.Orders.Services;
using OrderTraining.Application.Orders.Dto;
using OrderTraining.Domain.Entities;

namespace OrderTraining.Infrastructure.Orders;

public class OrderServiceInMemory : IOrderService
{
    private static readonly List<Order> _orders = new();

    public Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        var order = new Order()
        {
          OrderNo = request.OrderNo,
          TotalAmount = request.TotalAmount,
          CreateByUserId = Guid.NewGuid()  
        };

        _orders.Add(order);
        return Task.FromResult(ToResponse(order));

    }

    public Task<bool> DeleteAsync(Guid id)
    {
        var findById = _orders.FirstOrDefault(x => x.Id == id);
        if (findById == null) return Task.FromResult(false);
        _orders.Remove(findById);
        return Task.FromResult(true);
        
    }

    public Task<List<OrderResponse>> GetAllAsync()
    {
        var result = _orders.Select(ToResponse).ToList();

        return Task.FromResult(result);
    }

    public Task<OrderResponse> GetByIdAsync(Guid id)
    {
        var findById = _orders.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(findById == null ? null : ToResponse(findById));
    }

    public Task<bool> UpdateAsync(Guid id, UpdateOrderRequest request)
    {
        var findById = _orders.FirstOrDefault(x => x.Id == id);
        if (findById == null) return Task.FromResult(false);

        findById.TotalAmount = request.TotalAmount;
        findById.Status = request.Status;

        return Task.FromResult(true);
        
    }

    private static OrderResponse ToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderNo = order.OrderNo,
            TotalAmount = order.TotalAmount,
            CreateAt = order.CreateAt,
            Status = order.Status
        };
    }
}