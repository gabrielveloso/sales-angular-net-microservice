using MediatR;

namespace Cart.Application.Carts.CreateCart
{
    public record CreateCartCommand(
        Guid? CartId
    ) : IRequest<CreateCartResult>;
}