using OrderTraining.Domain.Enums;

namespace OrderTraining.Application.Orders.Dto;

public class OrderResponse
{
    public Guid Id {get; set; }
    public string OrderNo {get; set; } = string.Empty;
    public decimal TotalAmount {get; set; }
    public OrderStatus Status {get; set; }
    public DateTime CreateAt {get; set; } = DateTime.UtcNow;
    // public Guid CreateByUserId {get; set; }


}