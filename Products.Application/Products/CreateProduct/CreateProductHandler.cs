
using MediatR;
using Products.Application.Products.CreateProduct;
using Products.Domain.Entities;
using Products.Domain.Interfaces;

namespace Products.Application.Products.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IProductRepository _repo;
        private readonly IEventBus _publish;

        public CreateProductHandler(
            IProductRepository repo,
            IEventBus publish)
        {
            _repo = repo;
            _publish = publish;
        }

        public async Task<Guid> Handle(
            CreateProductCommand request,
            CancellationToken ct)
        {

            var validation = new CreateProductValidator();
            var validationResult = await validation.ValidateAsync(request, ct);

            if (!validationResult.IsValid)
            {
                throw new ArgumentException("Invalid product data");
            }

            var product = new Product(
                Guid.NewGuid(),
                request.Name,
                request.Price,
                request.Description,
                request.Category);            

            await _repo.CreateAsync(product, ct);

            await _publish.Publish(new CreatedProductEvent
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            }, ct);

            return product.Id;
        }
    }
}