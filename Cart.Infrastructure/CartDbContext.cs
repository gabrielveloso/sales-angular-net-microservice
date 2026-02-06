using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cart.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cart.Infrastructure
{
    public class CartDbContext : DbContext
{
    public DbSet<CartEntity> Carts => Set<CartEntity>();
    public DbSet<ProductCache> ProductCache => Set<ProductCache>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<CartEntity>()
          .HasMany(c => c.Items)
          .WithOne();

        mb.Entity<CartEntity>()
          .OwnsMany(c => c.Items);
    }
}

}