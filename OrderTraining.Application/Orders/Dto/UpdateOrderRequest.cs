using System.ComponentModel.DataAnnotations;
using OrderTraining.Domain.Enums;
namespace OrderTraining.Application.Orders.Dto;

public class UpdateOrderRequest
{
    [Range(1, double.MaxValue)]
    public decimal TotalAmount { get; set; }
    [Required]
    public OrderStatus Status { get; set; }
}