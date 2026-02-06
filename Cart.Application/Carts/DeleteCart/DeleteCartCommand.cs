using MediatR;

namespace Cart.Application.Carts.DeleteCart
{
    public record DeleteCartCommand(
        Guid CartId
    ) : IRequest<DeleteCartResult>;
}