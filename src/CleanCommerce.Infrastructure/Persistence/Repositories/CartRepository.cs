using CleanCommerce.Domain.Entities;
using CleanCommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanCommerce.Infrastructure.Persistence.Repositories;

public class CartRepository(ApplicationDbContext context)
    : Repository<CartItem>(context), ICartRepository
{
    public async Task<IEnumerable<CartItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await DbSet.Where(c => c.UserId == userId).ToListAsync(cancellationToken);

    public async Task<CartItem?> GetByUserAndProductAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId, cancellationToken);

    public async Task ClearCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var items = await DbSet.Where(c => c.UserId == userId).ToListAsync(cancellationToken);
        DbSet.RemoveRange(items);
    }
}
