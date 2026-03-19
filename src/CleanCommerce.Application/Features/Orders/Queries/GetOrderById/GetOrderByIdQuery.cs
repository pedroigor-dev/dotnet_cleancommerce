using CleanCommerce.Application.DTOs.Order;
using MediatR;

namespace CleanCommerce.Application.Features.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid Id, Guid UserId) : IRequest<OrderDto>;
