using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Domain.Enums;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateOrderStatusCommand>
{
    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdWithItemsAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Order), request.OrderId);

        if (!request.IsAdmin && order.UserId != request.UserId)
            throw new UnauthorizedAccessException("Access denied.");

        switch (request.NewStatus)
        {
            case OrderStatus.Confirmed: order.Confirm(); break;
            case OrderStatus.Shipped: order.Ship(); break;
            case OrderStatus.Delivered: order.Deliver(); break;
            case OrderStatus.Cancelled: order.Cancel(); break;
            default: throw new InvalidOperationException($"Invalid status transition to '{request.NewStatus}'.");
        }

        orderRepository.Update(order);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
