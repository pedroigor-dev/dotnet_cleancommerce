using MediatR;

namespace CleanCommerce.Application.Features.Cart.Commands.ClearCart;

public record ClearCartCommand(Guid UserId) : IRequest;
