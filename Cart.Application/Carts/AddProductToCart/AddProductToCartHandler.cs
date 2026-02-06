using MediatR;
using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using FluentValidation;

namespace Cart.Application.Carts.AddProductToCart
{
    public class AddProductToCartHandler : IRequestHandler<AddProductToCartCommand, AddProductToCartResult>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IValidator<AddProductToCartCommand> _validator;

        public AddProductToCartHandler(ICartRepository cartRepository, IValidator<AddProductToCartCommand> validator)
        {
            _cartRepository = cartRepository;
            _validator = validator;
        }

        public async Task<AddProductToCartResult> Handle(AddProductToCartCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
                throw new ArgumentException("Cart not found");

            var cartItem = new CartItem
            {
                ProductId = request.ProductId,
                Name = request.ProductName,
                Price = request.Price,
            };

            cart.AddItem(cartItem);
            var updatedCart = await _cartRepository.UpdateAsync(cart, cancellationToken);

            return new AddProductToCartResult(
                updatedCart.Id,
                updatedCart.Items,
                updatedCart.TotalPrice,
                updatedCart.Discount,
                updatedCart.Status
            );
        }
    }
}