using FluentValidation;
using MediatR;
using Products.Domain.Interfaces;

namespace Products.Application.Products.GetProduct
{
    public class GetProductHandler : IRequestHandler<GetProductQuery, GetProductResult>
    {
        private readonly IProductRepository _repo;
        private readonly IValidator<GetProductQuery> _validator;

        public GetProductHandler(IProductRepository repo, IValidator<GetProductQuery> validator)
        {
            _repo = repo;
            _validator = validator;
        }

        public async Task<GetProductResult> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var product = await _repo.GetByIdAsync(request.Id, cancellationToken);
            if (product is null)
            {
                throw new ArgumentException("Product not found");
            }

            return new GetProductResult(
                product.Id,
                product.Name,
                product.Price,
                product.Description,
                product.Category);
        }
    }
}