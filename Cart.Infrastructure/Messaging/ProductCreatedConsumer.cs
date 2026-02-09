using BuildingBlocks.Contracts.Products;
using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using MassTransit;

namespace Cart.Infrastructure.Messaging
{
    public class ProductCreatedConsumer : IConsumer<ProductCreatedIntegrationEvent>
    {
        private readonly IProductCacheRepository _repository;

        public ProductCreatedConsumer(IProductCacheRepository repository)
        {
            _repository = repository;
        }

        public async Task Consume(ConsumeContext<ProductCreatedIntegrationEvent> context)
        {
            var message = context.Message;
            var cache = new ProductCache
            {
                ProductId = message.Id,
                Name = message.Name,
                Price = message.Price
            };

            await _repository.UpsertAsync(cache, context.CancellationToken);
        }
    }
}
