
using MediatR;

namespace Products.Application.Products.CreateProduct
{
        public record CreateProductCommand(
        string Name,
        decimal Price,
        string Description,
        string Category
        ) : IRequest<Guid>;
    }