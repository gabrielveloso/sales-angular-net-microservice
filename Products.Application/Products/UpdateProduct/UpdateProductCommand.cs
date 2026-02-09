using MediatR;

namespace Products.Application.Products.UpdateProduct
{
    public record UpdateProductCommand(
        Guid Id,
        string Name,
        decimal Price,
        string Description,
        string Category
    ) : IRequest<bool>;
}