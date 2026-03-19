using CleanCommerce.Domain.Entities;
using CleanCommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanCommerce.Infrastructure.Persistence.Repositories;

public class OrderRepository(ApplicationDbContext context)
    : Repository<Order>(context), IOrderRepository
{
    public async Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
}
