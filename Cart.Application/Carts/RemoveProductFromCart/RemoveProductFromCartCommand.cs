using MediatR;

namespace Cart.Application.Carts.RemoveProductFromCart
{
    public record RemoveProductFromCartCommand(
        Guid CartId,
        Guid ProductId
    ) : IRequest<RemoveProductFromCartResult>;
}