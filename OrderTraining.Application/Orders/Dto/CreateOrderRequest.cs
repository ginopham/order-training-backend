namespace OrderTraining.Application.Orders.Dto;

public class CreateOrderRequest
{
    public string OrderNo {get; set;} = string.Empty;
    public decimal TotalAmount {get; set;}

}