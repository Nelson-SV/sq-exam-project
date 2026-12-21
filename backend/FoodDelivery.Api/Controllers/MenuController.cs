using FoodDelivery.Api.Dtos;
using FoodDelivery.Service;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("menu")]
public class MenuController(ICheckoutService checkout) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MenuItemDto>>> GetMenu()
    {
        var menu = await checkout.GetMenuAsync();
        var items = menu.Select(item => new MenuItemDto(item.Id, item.Name, item.Price)).ToList();
        return Ok(items);
    }
}
