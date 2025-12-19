using OrderTraining.Domain.Enums;
namespace OrderTraining.Application.Orders.Dto;

public class UpdateOrderRequest
{
    public decimal TotalAmount {get; set; }
    public OrderStatus Status {get; set; }
}