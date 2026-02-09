using BuildingBlocks.Contracts.Products;
using Cart.Domain.Interfaces;
using MassTransit;

namespace Cart.Infrastructure.Messaging
{
    public class ProductDeletedConsumer : IConsumer<ProductDeletedIntegrationEvent>
    {
        private readonly IProductCacheRepository _repository;

        public ProductDeletedConsumer(IProductCacheRepository repository)
        {
            _repository = repository;
        }

        public async Task Consume(ConsumeContext<ProductDeletedIntegrationEvent> context)
        {
            await _repository.DeleteAsync(context.Message.Id, context.CancellationToken);
        }
    }
}
