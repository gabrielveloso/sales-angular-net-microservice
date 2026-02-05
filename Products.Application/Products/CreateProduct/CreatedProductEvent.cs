using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Products.Application.Products.CreateProduct
{
    public class CreatedProductEvent
    {
        public Guid Id { get; set; }
        public string Name { get; set; }    
        public decimal Price { get; set; }
    }
}