using MediatR;
using Products.Domain.Interfaces;

namespace Products.Application.Products.GetAllProducts
{
    public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, GetAllProductsResult>
    {
        private readonly IProductRepository _repository;

        public GetAllProductsHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetAllProductsResult> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _repository.GetAllAsync(cancellationToken);
            
            var productDtos = products.Select(p => new ProductDto(
                p.Id,
                p.Name,
                p.Price,
                p.Description,
                p.Category
            )).ToList();

            return new GetAllProductsResult(productDtos);
        }
    }
}