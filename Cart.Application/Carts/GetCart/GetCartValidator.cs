using FluentValidation;

namespace Cart.Application.Carts.GetCart
{
    public class GetCartValidator : AbstractValidator<GetCartQuery>
    {
        public GetCartValidator()
        {
            RuleFor(x => x.CartId)
                .NotEmpty()
                .WithMessage("Cart ID is required");
        }
    }
}