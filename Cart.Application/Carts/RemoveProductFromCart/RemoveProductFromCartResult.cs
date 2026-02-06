using Cart.Domain.Entities;

namespace Cart.Application.Carts.RemoveProductFromCart
{
    public record RemoveProductFromCartResult(
        Guid Id,
        List<CartItem> Items,
        decimal TotalPrice,
        decimal Discount,
        CartStatus Status
    );
}