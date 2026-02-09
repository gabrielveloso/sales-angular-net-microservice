using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cart.Infrastructure.Repositories
{
    public class ProductCacheRepository : IProductCacheRepository
    {
        private readonly CartDbContext _context;

        public ProductCacheRepository(CartDbContext context)
        {
            _context = context;
        }

        public async Task<ProductCache?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            return await _context.ProductCache
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == productId, cancellationToken);
        }

        public async Task UpsertAsync(ProductCache product, CancellationToken cancellationToken = default)
        {
            var existing = await _context.ProductCache
                .FirstOrDefaultAsync(p => p.ProductId == product.ProductId, cancellationToken);

            if (existing is null)
            {
                await _context.ProductCache.AddAsync(product, cancellationToken);
            }
            else
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ProductCache.FirstOrDefaultAsync(p => p.ProductId == productId, cancellationToken);
            if (entity is null)
            {
                return;
            }

            _context.ProductCache.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
