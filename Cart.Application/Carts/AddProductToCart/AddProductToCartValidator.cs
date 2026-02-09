using FluentValidation;

namespace Cart.Application.Carts.AddProductToCart
{
    public class AddProductToCartValidator : AbstractValidator<AddProductToCartCommand>
    {
        public AddProductToCartValidator()
        {
            RuleFor(x => x.CartId)
                .NotEmpty()
                .WithMessage("Cart ID is required");

            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0")
                .LessThanOrEqualTo(20)
                .WithMessage("Quantity cannot exceed 20 per item");
        }
    }
}