using Cart.Domain.Exceptions;

namespace Cart.Domain.Entities
{   

    public class CartEntity
    {
        private const int MaxProducts = 20;
        private const int DiscountThreshold = 10;
        private const decimal DiscountPercentage = 0.10m;

        public Guid Id { get; set; }
        public List<CartItem> Items { get; private set; } = new();
        public decimal TotalPrice { get; private set; }
        public decimal Discount { get; private set; }
        public CartStatus Status { get; private set; } = CartStatus.Open;

        public void AddItem(CartItem item)
        {
            EnsureCartIsOpen();

            if (item.Quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            if (item.UnitPrice <= 0)
                throw new DomainException("Unit price must be greater than zero");

            if (string.IsNullOrWhiteSpace(item.Name))
                throw new DomainException("Product name is required");

            if (GetTotalQuantity() + item.Quantity > MaxProducts)
                throw new DomainException("Cart limit exceeded");

            var existingItem = Items.FirstOrDefault(x => x.ProductId == item.ProductId);
            if (existingItem is null)
            {
                Items.Add(item);
            }
            else
            {
                existingItem.Quantity += item.Quantity;
                existingItem.UnitPrice = item.UnitPrice;
                existingItem.Name = item.Name;
            }

            Recalculate();
        }

        public void RemoveItem(Guid productId)
        {
            EnsureCartIsOpen();

            var existingItem = Items.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem is null)
                throw new DomainException("Product not found in cart");

            Items.Remove(existingItem);
            Recalculate();
        }

        public void Checkout()
        {
            EnsureCartIsOpen();

            if (!Items.Any())
                throw new DomainException("Cannot finalize an empty cart");

            Status = CartStatus.Closed;
        }

        private int GetTotalQuantity() => Items.Sum(x => x.Quantity);

        private void Recalculate()
        {
            var subtotal = Items.Sum(x => x.LineTotal);
            var totalQuantity = GetTotalQuantity();
            Discount = totalQuantity > DiscountThreshold ? subtotal * DiscountPercentage : 0;
            TotalPrice = subtotal - Discount;
        }

        private void EnsureCartIsOpen()
        {
            if (Status != CartStatus.Open)
                throw new DomainException("Cart is already closed");
        }
    }

    
}