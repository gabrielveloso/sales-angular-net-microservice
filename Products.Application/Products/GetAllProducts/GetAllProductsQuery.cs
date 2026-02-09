using MediatR;

namespace Products.Application.Products.GetAllProducts
{
    public record GetAllProductsQuery() : IRequest<GetAllProductsResult>;
}