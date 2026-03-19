using CleanCommerce.Application.DTOs.Order;
using MediatR;

namespace CleanCommerce.Application.Features.Orders.Queries.GetOrders;

public record GetOrdersQuery(Guid UserId) : IRequest<IEnumerable<OrderDto>>;
