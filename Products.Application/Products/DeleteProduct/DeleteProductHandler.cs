using BuildingBlocks.Contracts.Products;
using FluentValidation;
using MediatR;
using Products.Domain.Interfaces;

namespace Products.Application.Products.DeleteProduct
{
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductRepository _repository;
        private readonly IEventBus _eventBus;
        private readonly IValidator<DeleteProductCommand> _validator;

        public DeleteProductHandler(
            IProductRepository repository,
            IEventBus eventBus,
            IValidator<DeleteProductCommand> validator)
        {
            _repository = repository;
            _eventBus = eventBus;
            _validator = validator;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existingProduct = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingProduct == null)
            {
                throw new ArgumentException("Product not found");
            }

            await _repository.DeleteAsync(request.Id, cancellationToken);

            await _eventBus.Publish(new ProductDeletedIntegrationEvent(existingProduct.Id), cancellationToken);
            return true;
        }
    }
}