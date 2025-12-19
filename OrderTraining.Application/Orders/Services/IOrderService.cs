
using OrderTraining.Application.Orders.Dto;

namespace OrderTraining.Application.Orders.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request);
    Task<List<OrderResponse>> GetAllAsync();
    Task<OrderResponse> GetByIdAsync(Guid id);
    Task<bool> UpdateAsync(Guid id, UpdateOrderRequest request);
    Task<bool> DeleteAsync(Guid id);

}