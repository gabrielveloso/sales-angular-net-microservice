using MediatR;
using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using FluentValidation;

namespace Cart.Application.Carts.CreateCart
{
    public class CreateCartHandler : IRequestHandler<CreateCartCommand, CreateCartResult>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IValidator<CreateCartCommand> _validator;

        public CreateCartHandler(ICartRepository cartRepository, IValidator<CreateCartCommand> validator)
        {
            _cartRepository = cartRepository;
            _validator = validator;
        }

        public async Task<CreateCartResult> Handle(CreateCartCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var cart = new CartEntity
            {
                Id = request.CartId ?? Guid.NewGuid()
            };

            var createdCart = await _cartRepository.CreateAsync(cart, cancellationToken);

            return new CreateCartResult(
                createdCart.Id,
                createdCart.Items,
                createdCart.TotalPrice,
                createdCart.Discount,
                createdCart.Status
            );
        }
    }
}