using MediatR;
using Cart.Domain.Entities;

namespace Cart.Application.Carts.AddProductToCart
{
    public record AddProductToCartCommand(
        Guid CartId,
        Guid ProductId,
        int Quantity
    ) : IRequest<AddProductToCartResult>;
}