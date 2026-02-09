using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Products.Domain.Entities;
using Products.Domain.Interfaces;

namespace Products.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly MongoContext _context;

        public ProductRepository(MongoContext ctx)
        {
            _context = ctx;
        }

        public async Task CreateAsync(Product product, CancellationToken cancellationToken = default)
            => await _context.Products.InsertOneAsync(product, cancellationToken: cancellationToken);

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => _context.Products
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _context.Products
                .Find(_ => true)
                .ToListAsync(cancellationToken);

        public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
            => await _context.Products
                .ReplaceOneAsync(x => x.Id == product.Id, product, cancellationToken: cancellationToken);

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.Products
                .DeleteOneAsync(x => x.Id == id, cancellationToken);
    }
}