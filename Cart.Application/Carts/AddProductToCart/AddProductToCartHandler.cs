using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace Cart.Application.Carts.AddProductToCart
{
    public class AddProductToCartHandler : IRequestHandler<AddProductToCartCommand, AddProductToCartResult>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductCacheRepository _productCacheRepository;
        private readonly IValidator<AddProductToCartCommand> _validator;

        public AddProductToCartHandler(
            ICartRepository cartRepository,
            IProductCacheRepository productCacheRepository,
            IValidator<AddProductToCartCommand> validator)
        {
            _cartRepository = cartRepository;
            _productCacheRepository = productCacheRepository;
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

            var cachedProduct = await _productCacheRepository.GetByIdAsync(request.ProductId, cancellationToken);
            if (cachedProduct is null)
            {
                throw new ArgumentException("Product not found in cache");
            }

            var cartItem = new CartItem
            {
                ProductId = cachedProduct.ProductId,
                Name = cachedProduct.Name,
                UnitPrice = cachedProduct.Price,
                Quantity = request.Quantity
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