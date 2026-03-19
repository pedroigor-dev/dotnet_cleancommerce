using System.Security.Claims;
using CleanCommerce.Application.Features.Orders.Commands.CreateOrder;
using CleanCommerce.Application.Features.Orders.Commands.UpdateOrderStatus;
using CleanCommerce.Application.Features.Orders.Queries.GetOrderById;
using CleanCommerce.Application.Features.Orders.Queries.GetOrders;
using CleanCommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsAdmin =>
        User.IsInRole("Admin");

    [HttpGet]
    public async Task<IActionResult> GetOrders(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOrdersQuery(CurrentUserId), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOrderByIdQuery(id, CurrentUserId), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(
            CurrentUserId,
            request.ShippingAddress,
            request.Items.Select(i => new CreateOrderItemRequest(i.ProductId, i.Quantity)));

        var id = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UpdateOrderStatusCommand(id, CurrentUserId, IsAdmin, request.Status),
            cancellationToken);
        return NoContent();
    }
}

public record CreateOrderRequest(string ShippingAddress, IEnumerable<OrderItemRequest> Items);
public record OrderItemRequest(Guid ProductId, int Quantity);
public record UpdateOrderStatusRequest(OrderStatus Status);
