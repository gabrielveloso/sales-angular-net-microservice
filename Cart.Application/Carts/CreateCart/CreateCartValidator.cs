using FluentValidation;

namespace Cart.Application.Carts.CreateCart
{
    public class CreateCartValidator : AbstractValidator<CreateCartCommand>
    {
        public CreateCartValidator()
        {
            // CartId is optional, so no validation needed currently
            // Could add business rules if needed
        }
    }
}