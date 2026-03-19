using CleanCommerce.Domain.Enums;
using MediatR;

namespace CleanCommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

public record UpdateOrderStatusCommand(Guid OrderId, Guid UserId, bool IsAdmin, OrderStatus NewStatus) : IRequest;
