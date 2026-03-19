using CleanCommerce.Domain.Enums;

namespace CleanCommerce.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public string ShippingAddress { get; private set; } = string.Empty;
    public decimal TotalAmount { get; private set; }

    public User User { get; private set; } = null!;

    private readonly List<OrderItem> _items = [];
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public static Order Create(Guid id, Guid userId, string shippingAddress, IEnumerable<OrderItem> items)
    {
        var order = new Order
        {
            Id = id,
            UserId = userId,
            ShippingAddress = shippingAddress,
            Status = OrderStatus.Pending
        };

        foreach (var item in items)
            order._items.Add(item);

        order.TotalAmount = order._items.Sum(i => i.TotalPrice);

        return order;
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be confirmed.");

        Status = OrderStatus.Confirmed;
        SetUpdatedAt();
    }

    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed orders can be shipped.");

        Status = OrderStatus.Shipped;
        SetUpdatedAt();
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Shipped || Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel a shipped or delivered order.");

        Status = OrderStatus.Cancelled;
        SetUpdatedAt();
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
            throw new InvalidOperationException("Only shipped orders can be marked as delivered.");

        Status = OrderStatus.Delivered;
        SetUpdatedAt();
    }
}
