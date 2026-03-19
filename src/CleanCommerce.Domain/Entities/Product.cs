namespace CleanCommerce.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private Product() { }

    public static Product Create(string name, string description, decimal price, int stock, string category)
    {
        return new Product
        {
            Name = name,
            Description = description,
            Price = price,
            Stock = stock,
            Category = category,
            IsActive = true
        };
    }

    public void Update(string name, string description, decimal price, int stock, string category)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        Category = category;
        SetUpdatedAt();
    }

    public void DeductStock(int quantity)
    {
        if (quantity > Stock)
            throw new InvalidOperationException($"Insufficient stock for product '{Name}'.");

        Stock -= quantity;
        SetUpdatedAt();
    }

    public void RestoreStock(int quantity)
    {
        Stock += quantity;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }
}
