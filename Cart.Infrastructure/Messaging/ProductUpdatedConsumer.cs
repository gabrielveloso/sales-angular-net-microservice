using BuildingBlocks.Contracts.Products;
using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using MassTransit;

namespace Cart.Infrastructure.Messaging
{
    public class ProductUpdatedConsumer : IConsumer<ProductUpdatedIntegrationEvent>
    {
        private readonly IProductCacheRepository _repository;

        public ProductUpdatedConsumer(IProductCacheRepository repository)
        {
            _repository = repository;
        }

        public async Task Consume(ConsumeContext<ProductUpdatedIntegrationEvent> context)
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
