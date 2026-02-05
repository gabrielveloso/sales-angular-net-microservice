using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Products.Application.Products.CreateProduct;

namespace Products.Application.Products.CreateProduct
{
    public class CreateProductValidator: AbstractValidator<CreateProductCommand>  
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(100).WithMessage("Product name must not exceed 100 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Product price must be greater than zero.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Product description must not exceed 500 characters.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Product category is required.")
                .MaximumLength(50).WithMessage("Product category must not exceed 50 characters.");
        }
    }
}