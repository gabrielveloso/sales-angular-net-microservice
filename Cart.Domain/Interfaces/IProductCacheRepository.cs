using Cart.Domain.Entities;

namespace Cart.Domain.Interfaces
{
    public interface IProductCacheRepository
    {
        Task<ProductCache?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default);
        Task UpsertAsync(ProductCache product, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid productId, CancellationToken cancellationToken = default);
    }
}
