
using Products.Domain.Entities;

namespace Products.Domain.Interfaces
{
    public interface IProductRepository
        {
            Task CreateAsync(Product product, CancellationToken cancellationToken = default);
            Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
            Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);
            Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
            Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        }
}