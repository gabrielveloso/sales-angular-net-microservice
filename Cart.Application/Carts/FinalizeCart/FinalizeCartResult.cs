using Cart.Domain.Entities;

namespace Cart.Application.Carts.FinalizeCart
{
    public record FinalizeCartResult(
        Guid Id,
        List<CartItem> Items,
        decimal TotalPrice,
        decimal Discount,
        CartStatus Status
    );
}