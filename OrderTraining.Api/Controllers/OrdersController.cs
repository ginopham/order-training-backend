
using Microsoft.AspNetCore.Mvc;
using OrderTraining.Application.Orders.Services;
using OrderTraining.Application.Orders.Dto;
using OrderTraining.Api.Common;

namespace OrderTraining.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderSevice;

    public OrdersController(IOrderService orderService)
    {
        _orderSevice = orderService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Create(CreateOrderRequest request)
    {
        var result = await _orderSevice.CreateAsync(request);
        return Ok(ApiResponse<OrderResponse>.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> GetById(Guid id)
    {
        var result = await _orderSevice.GetByIdAsync(id);

        if (result == null) return Ok(ApiResponse<OrderResponse>.Fail($"Order id: {id} is not found"));
        return Ok(ApiResponse<OrderResponse>.Ok(result));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<OrderResponse>>>> GetAll()
    {
        var result = await _orderSevice.GetAllAsync();
        return Ok(ApiResponse<List<OrderResponse>>.Ok(result));

    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _orderSevice.DeleteAsync(id);
        if (!result) return NotFound(ApiResponse<string>.Fail($"Order id: {id} is not found"));
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateOrderRequest request)
    {
        var result = await _orderSevice.UpdateAsync(id, request);
        if (!result) return NotFound(ApiResponse<string>.Fail($"Order id: {id} is not found"));
        return NoContent();
    }


}