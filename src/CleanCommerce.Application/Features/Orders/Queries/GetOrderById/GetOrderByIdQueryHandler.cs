using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Application.DTOs.Order;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdWithItemsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Order), request.Id);

        if (order.UserId != request.UserId)
            throw new UnauthorizedAccessException("Access denied.");

        return new OrderDto(
            order.Id, order.UserId, order.Status, order.ShippingAddress, order.TotalAmount, order.CreatedAt,
            order.Items.Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.TotalPrice)));
    }
}
