using CleanCommerce.Application.DTOs.Auth;
using MediatR;

namespace CleanCommerce.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Name, string Email, string Password) : IRequest<AuthResponseDto>;
