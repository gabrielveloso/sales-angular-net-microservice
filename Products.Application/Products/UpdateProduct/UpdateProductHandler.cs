using BuildingBlocks.Contracts.Products;
using FluentValidation;
using MediatR;
using Products.Domain.Entities;
using Products.Domain.Interfaces;

namespace Products.Application.Products.UpdateProduct
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IProductRepository _repository;
        private readonly IEventBus _eventBus;
        private readonly IValidator<UpdateProductCommand> _validator;

        public UpdateProductHandler(
            IProductRepository repository,
            IEventBus eventBus,
            IValidator<UpdateProductCommand> validator)
        {
            _repository = repository;
            _eventBus = eventBus;
            _validator = validator;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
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

            var updatedProduct = new Product(
                request.Id,
                request.Name,
                request.Price,
                request.Description,
                request.Category
            );

            await _repository.UpdateAsync(updatedProduct, cancellationToken);

            await _eventBus.Publish(new ProductUpdatedIntegrationEvent(
                updatedProduct.Id,
                updatedProduct.Name,
                updatedProduct.Price,
                updatedProduct.Description,
                updatedProduct.Category), cancellationToken);
            return true;
        }
    }
}