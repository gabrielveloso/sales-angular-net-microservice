using BuildingBlocks.Contracts.Products;
using FluentValidation;
using MediatR;
using Products.Domain.Entities;
using Products.Domain.Interfaces;

namespace Products.Application.Products.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IProductRepository _repo;
        private readonly IEventBus _publish;
        private readonly IValidator<CreateProductCommand> _validator;

        public CreateProductHandler(
            IProductRepository repo,
            IEventBus publish,
            IValidator<CreateProductCommand> validator)
        {
            _repo = repo;
            _publish = publish;
            _validator = validator;
        }

        public async Task<Guid> Handle(
            CreateProductCommand request,
            CancellationToken ct)
        {
            var validationResult = await _validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var product = new Product(
                Guid.NewGuid(),
                request.Name,
                request.Price,
                request.Description,
                request.Category);            

            await _repo.CreateAsync(product, ct);

            await _publish.Publish(new ProductCreatedIntegrationEvent(
                product.Id,
                product.Name,
                product.Price,
                product.Description,
                product.Category), ct);

            return product.Id;
        }
    }
}