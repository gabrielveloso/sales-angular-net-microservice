using FluentValidation;

namespace Cart.Application.Carts.FinalizeCart
{
    public class FinalizeCartValidator : AbstractValidator<FinalizeCartCommand>
    {
        public FinalizeCartValidator()
        {
            RuleFor(x => x.CartId)
                .NotEmpty()
                .WithMessage("Cart ID is required");
        }
    }
}