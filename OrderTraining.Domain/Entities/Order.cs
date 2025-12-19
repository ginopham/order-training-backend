using OrderTraining.Domain.Enums;

namespace OrderTraining.Domain.Entities;

public class Order
{
    public Guid Id {get; set; } = Guid.NewGuid();
    public string OrderNo {get; set; } = string.Empty;
    public decimal TotalAmount {get; set; }
    public OrderStatus Status {get; set; }
    public DateTime CreateAt {get; set; } = DateTime.UtcNow;
    public Guid CreateByUserId {get; set; }

}