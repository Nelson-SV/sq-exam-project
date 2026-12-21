using FoodDelivery.Api.Dtos;
using FoodDelivery.Service;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

[ApiController]
public class CheckoutController(ICheckoutService checkout) : ControllerBase
{
    [HttpPost("quotes")]
    public async Task<ActionResult<QuoteDto>> GetQuote(CheckoutRequestDto request)
    {
        try
        {
            var quote = await checkout.GetQuoteAsync(request.ToRequest());
            return Ok(new QuoteDto(quote));
        }
        catch (CheckoutException error)
        {
            return BadRequest(new ErrorDto(error.Code, error.Message));
        }
    }

    [HttpPost("orders")]
    public async Task<ActionResult<OrderDto>> PlaceOrder(CheckoutRequestDto request)
    {
        try
        {
            var order = await checkout.PlaceOrderAsync(request.ToRequest());
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new OrderDto(order));
        }
        catch (CheckoutException error)
        {
            return BadRequest(new ErrorDto(error.Code, error.Message));
        }
    }

    [HttpGet("orders/{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetOrder(Guid id)
    {
        var order = await checkout.GetOrderAsync(id);
        if (order is null)
            return NotFound();

        return Ok(new OrderDto(order));
    }
}
