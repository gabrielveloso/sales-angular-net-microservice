using Cart.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace Cart.Application.Carts.RemoveProductFromCart
{
    public class RemoveProductFromCartHandler : IRequestHandler<RemoveProductFromCartCommand, RemoveProductFromCartResult>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IValidator<RemoveProductFromCartCommand> _validator;

        public RemoveProductFromCartHandler(
            ICartRepository cartRepository,
            IValidator<RemoveProductFromCartCommand> validator)
        {
            _cartRepository = cartRepository;
            _validator = validator;
        }

        public async Task<RemoveProductFromCartResult> Handle(RemoveProductFromCartCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
                throw new ArgumentException("Cart not found");

            cart.RemoveItem(request.ProductId);
            var updatedCart = await _cartRepository.UpdateAsync(cart, cancellationToken);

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