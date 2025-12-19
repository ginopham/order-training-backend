using System.ComponentModel.DataAnnotations;

namespace OrderTraining.Application.Orders.Dto;

public class CreateOrderRequest
{
    [Required]
    [MaxLength(50)]
    public string OrderNo { get; set; } = string.Empty;
    [Range(1, double.MaxValue)]
    public decimal TotalAmount { get; set; }

}