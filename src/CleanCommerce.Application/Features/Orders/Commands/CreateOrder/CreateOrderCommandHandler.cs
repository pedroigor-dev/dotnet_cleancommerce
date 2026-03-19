using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Domain.Entities;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    ICartRepository cartRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateOrderCommand, Guid>
{
    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var orderId = Guid.NewGuid();
        var orderItems = new List<OrderItem>();

        foreach (var item in request.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);

            if (!product.IsActive)
                throw new InvalidOperationException($"Product '{product.Name}' is not available.");

            product.DeductStock(item.Quantity);
            productRepository.Update(product);

            orderItems.Add(OrderItem.Create(orderId, product.Id, product.Name, product.Price, item.Quantity));
        }

        var order = Order.Create(orderId, request.UserId, request.ShippingAddress, orderItems);

        await orderRepository.AddAsync(order, cancellationToken);
        await cartRepository.ClearCartAsync(request.UserId, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return order.Id;
    }
}
