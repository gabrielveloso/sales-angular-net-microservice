using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Cart.Domain.Entities;

namespace Cart.Domain.Interfaces
{
    public interface ICartRepository
    {
        Task<CartEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CartEntity> CreateAsync(CartEntity cart, CancellationToken cancellationToken = default);
        Task<CartEntity> UpdateAsync(CartEntity cart, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}