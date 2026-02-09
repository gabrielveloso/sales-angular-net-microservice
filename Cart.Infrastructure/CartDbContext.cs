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
    public CartDbContext(DbContextOptions<CartDbContext> options) : base(options)
    {
    }

    public DbSet<CartEntity> Carts => Set<CartEntity>();
    public DbSet<ProductCache> ProductCache => Set<ProductCache>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        
        mb.Entity<CartEntity>()
          .OwnsMany(c => c.Items);

        mb.Entity<ProductCache>()
          .HasKey(p => p.ProductId);
    }
}

}