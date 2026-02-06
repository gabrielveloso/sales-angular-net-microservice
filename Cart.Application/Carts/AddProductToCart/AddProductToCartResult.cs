using Cart.Domain.Entities;

namespace Cart.Application.Carts.AddProductToCart
{
    public record AddProductToCartResult(
        Guid Id,
        List<CartItem> Items,
        decimal TotalPrice,
        decimal Discount,
        CartStatus Status
    );
}