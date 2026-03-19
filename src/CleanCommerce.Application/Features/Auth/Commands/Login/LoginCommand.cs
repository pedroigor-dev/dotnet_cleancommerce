using CleanCommerce.Application.DTOs.Auth;
using MediatR;

namespace CleanCommerce.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;
