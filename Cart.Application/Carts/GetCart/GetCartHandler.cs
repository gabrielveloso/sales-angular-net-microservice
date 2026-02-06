using MediatR;
using Cart.Domain.Interfaces;
using FluentValidation;

namespace Cart.Application.Carts.GetCart
{
    public class GetCartHandler : IRequestHandler<GetCartQuery, GetCartResult>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IValidator<GetCartQuery> _validator;

        public GetCartHandler(ICartRepository cartRepository, IValidator<GetCartQuery> validator)
        {
            _cartRepository = cartRepository;
            _validator = validator;
        }

        public async Task<GetCartResult> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
                throw new ArgumentException("Cart not found");

            return new GetCartResult(
                cart.Id,
                cart.Items,
                cart.TotalPrice,
                cart.Discount,
                cart.Status
            );
        }
    }
}