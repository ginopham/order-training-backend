
using Microsoft.AspNetCore.Mvc;
using OrderTraining.Application.Orders.Services;
using OrderTraining.Application.Orders.Dto;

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
    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        var result = await _orderSevice.CreateAsync(request);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _orderSevice.GetByIdAsync(id);
        if(result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() {
        var result = await _orderSevice.GetAllAsync();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id) {
        var success  = await _orderSevice.DeleteAsync(id);
        if(!success ) return NotFound();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateOrderRequest request) {
        var success  = await _orderSevice.UpdateAsync(id, request);
        if(!success ) return NotFound();
        return NoContent();
    }


}