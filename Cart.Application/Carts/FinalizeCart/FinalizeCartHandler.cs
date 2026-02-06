using MediatR;
using Cart.Domain.Interfaces;
using FluentValidation;

namespace Cart.Application.Carts.FinalizeCart
{
    public class FinalizeCartHandler : IRequestHandler<FinalizeCartCommand, FinalizeCartResult>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IValidator<FinalizeCartCommand> _validator;

        public FinalizeCartHandler(ICartRepository cartRepository, IValidator<FinalizeCartCommand> validator)
        {
            _cartRepository = cartRepository;
            _validator = validator;
        }

        public async Task<FinalizeCartResult> Handle(FinalizeCartCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
                throw new ArgumentException("Cart not found");

            if (cart.Items.Count == 0)
                throw new InvalidOperationException("Cannot finalize an empty cart");

            cart.Checkout();
            var finalizedCart = await _cartRepository.UpdateAsync(cart, cancellationToken);

            return new FinalizeCartResult(
                finalizedCart.Id,
                finalizedCart.Items,
                finalizedCart.TotalPrice,
                finalizedCart.Discount,
                finalizedCart.Status
            );
        }
    }
}