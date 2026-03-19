using CleanCommerce.Application.DTOs.Cart;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Cart.Queries.GetCart;

public class GetCartQueryHandler(
    ICartRepository cartRepository,
    IProductRepository productRepository) : IRequestHandler<GetCartQuery, CartDto>
{
    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cartItems = await cartRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        var itemList = cartItems.ToList();

        var dtos = new List<CartItemDto>();

        foreach (var item in itemList)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null) continue;

            dtos.Add(new CartItemDto(
                item.Id,
                product.Id,
                product.Name,
                product.Price,
                item.Quantity,
                product.Price * item.Quantity));
        }

        return new CartDto(dtos, dtos.Sum(d => d.TotalPrice));
    }
}
