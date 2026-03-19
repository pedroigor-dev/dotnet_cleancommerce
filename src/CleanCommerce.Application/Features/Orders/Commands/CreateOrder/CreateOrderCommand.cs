using MediatR;

namespace CleanCommerce.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderItemRequest(Guid ProductId, int Quantity);

public record CreateOrderCommand(
    Guid UserId,
    string ShippingAddress,
    IEnumerable<CreateOrderItemRequest> Items) : IRequest<Guid>;
