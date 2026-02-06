using FluentValidation;

namespace Cart.Application.Carts.RemoveProductFromCart
{
    public class RemoveProductFromCartValidator : AbstractValidator<RemoveProductFromCartCommand>
    {
        public RemoveProductFromCartValidator()
        {
            RuleFor(x => x.CartId)
                .NotEmpty()
                .WithMessage("Cart ID is required");

            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required");
        }
    }
}