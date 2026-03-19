using System.Security.Claims;
using CleanCommerce.Application.Features.Cart.Commands.AddToCart;
using CleanCommerce.Application.Features.Cart.Commands.ClearCart;
using CleanCommerce.Application.Features.Cart.Commands.RemoveFromCart;
using CleanCommerce.Application.Features.Cart.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCartQuery(CurrentUserId), cancellationToken);
        return Ok(result);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new AddToCartCommand(CurrentUserId, request.ProductId, request.Quantity), cancellationToken);
        return Ok();
    }

    [HttpDelete("items/{cartItemId:guid}")]
    public async Task<IActionResult> RemoveFromCart(Guid cartItemId, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveFromCartCommand(CurrentUserId, cartItemId), cancellationToken);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart(CancellationToken cancellationToken)
    {
        await mediator.Send(new ClearCartCommand(CurrentUserId), cancellationToken);
        return NoContent();
    }
}

public record AddToCartRequest(Guid ProductId, int Quantity);
