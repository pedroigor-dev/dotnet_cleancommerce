using CleanCommerce.Domain.Enums;

namespace CleanCommerce.Application.DTOs.Order;

public record OrderDto(
    Guid Id,
    Guid UserId,
    OrderStatus Status,
    string ShippingAddress,
    decimal TotalAmount,
    DateTime CreatedAt,
    IEnumerable<OrderItemDto> Items
);

public record OrderItemDto(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal TotalPrice
);
