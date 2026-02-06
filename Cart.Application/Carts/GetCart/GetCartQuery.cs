using MediatR;
using Cart.Domain.Entities;

namespace Cart.Application.Carts.GetCart
{
    public record GetCartQuery(
        Guid CartId
    ) : IRequest<GetCartResult>;
}