using MediatR;
using Cart.Domain.Interfaces;
using FluentValidation;

namespace Cart.Application.Carts.DeleteCart
{
    public class DeleteCartHandler : IRequestHandler<DeleteCartCommand, DeleteCartResult>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IValidator<DeleteCartCommand> _validator;

        public DeleteCartHandler(ICartRepository cartRepository, IValidator<DeleteCartCommand> validator)
        {
            _cartRepository = cartRepository;
            _validator = validator;
        }

        public async Task<DeleteCartResult> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var success = await _cartRepository.DeleteAsync(request.CartId, cancellationToken);
            return new DeleteCartResult(success);
        }
    }
}