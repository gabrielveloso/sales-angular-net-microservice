using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Products.Application.Products.GetProduct
{
    public record GetProductResult(
        Guid Id,
        string Name,
        decimal Price,
        string Description,
        string Category
    );
}