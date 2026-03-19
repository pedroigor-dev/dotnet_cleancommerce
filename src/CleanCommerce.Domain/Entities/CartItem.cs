namespace CleanCommerce.Domain.Entities;

public class CartItem : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }

    private CartItem() { }

    public static CartItem Create(Guid userId, Guid productId, int quantity)
    {
        return new CartItem
        {
            UserId = userId,
            ProductId = productId,
            Quantity = quantity
        };
    }

    public void UpdateQuantity(int quantity)
    {
        Quantity = quantity;
        SetUpdatedAt();
    }
}
