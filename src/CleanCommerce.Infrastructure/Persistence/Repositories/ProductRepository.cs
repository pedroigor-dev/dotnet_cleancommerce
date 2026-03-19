using CleanCommerce.Domain.Entities;
using CleanCommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanCommerce.Infrastructure.Persistence.Repositories;

public class ProductRepository(ApplicationDbContext context)
    : Repository<Product>(context), IProductRepository
{
    public async Task<IEnumerable<Product>> GetActivesAsync(CancellationToken cancellationToken = default)
        => await DbSet.Where(p => p.IsActive).ToListAsync(cancellationToken);

    public async Task<IEnumerable<Product>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
        => await DbSet.Where(p => p.IsActive && p.Category == category).ToListAsync(cancellationToken);
}
