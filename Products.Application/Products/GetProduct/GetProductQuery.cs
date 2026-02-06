using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Products.Application.Products.GetProduct
{
    public record GetProductQuery( Guid Id ) : IRequest<GetProductResult>;
}