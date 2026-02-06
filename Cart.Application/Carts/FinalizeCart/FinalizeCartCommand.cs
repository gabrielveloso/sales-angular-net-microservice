using MediatR;

namespace Cart.Application.Carts.FinalizeCart
{
    public record FinalizeCartCommand(
        Guid CartId
    ) : IRequest<FinalizeCartResult>;
}