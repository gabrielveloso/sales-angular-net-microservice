using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Products.Domain.Interfaces;

namespace Products.Application.Products.GetProduct
{
    public class GetProductHandler : IRequestHandler<GetProductQuery, GetProductResult>
    {
        private readonly IProductRepository _repo;
        public GetProductHandler(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<GetProductResult> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {

           var validator = new GetProductValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new ArgumentException("Invalid product ID");
            }
            
           var product = await _repo.GetByIdAsync(request.Id, cancellationToken)
                .ContinueWith(task =>
                {
                    var product = task.Result;
                    if (product is null)
                        throw new ArgumentException("Product not found");

                    return new GetProductResult(
                        product.Id,
                        product.Name,
                        product.Price,
                        product.Description,
                        product.Category
                    );
                }, cancellationToken);

            return product;
        }
    }
}