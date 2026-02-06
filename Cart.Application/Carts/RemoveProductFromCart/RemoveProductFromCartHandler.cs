using MediatR;
using Cart.Domain.Interfaces;

namespace Cart.Application.Carts.RemoveProductFromCart
{
    public class RemoveProductFromCartHandler : IRequestHandler<RemoveProductFromCartCommand, RemoveProductFromCartResult>
    {
        private readonly ICartRepository _cartRepository;

        public RemoveProductFromCartHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<RemoveProductFromCartResult> Handle(RemoveProductFromCartCommand request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetByIdAsync(request.CartId);
            if (cart == null)
                throw new ArgumentException("Cart not found");

            cart.RemoveItem(request.ProductId);
            var updatedCart = await _cartRepository.UpdateAsync(cart);

            return new RemoveProductFromCartResult(
                updatedCart.Id,
                updatedCart.Items,
                updatedCart.TotalPrice,
                updatedCart.Discount,
                updatedCart.Status
            );
        }
    }
}