using MediatR;

namespace Products.Application.Products.DeleteProduct
{
    public record DeleteProductCommand(Guid Id) : IRequest<bool>;
}