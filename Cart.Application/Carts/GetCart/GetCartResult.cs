using Cart.Domain.Entities;

namespace Cart.Application.Carts.GetCart
{
    public record GetCartResult(
        Guid Id,
        List<CartItem> Items,
        decimal TotalPrice,
        decimal Discount,
        CartStatus Status
    );
}