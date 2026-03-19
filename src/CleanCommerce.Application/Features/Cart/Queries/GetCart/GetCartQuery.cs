using CleanCommerce.Application.DTOs.Cart;
using MediatR;

namespace CleanCommerce.Application.Features.Cart.Queries.GetCart;

public record GetCartQuery(Guid UserId) : IRequest<CartDto>;
