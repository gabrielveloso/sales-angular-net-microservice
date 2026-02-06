using Cart.Domain.Entities;

namespace Cart.Application.Carts.CreateCart
{
    public record CreateCartResult(
        Guid Id,
        List<CartItem> Items,
        decimal TotalPrice,
        decimal Discount,
        CartStatus Status
    );
}