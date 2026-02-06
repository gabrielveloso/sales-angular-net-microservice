using Cart.Domain.Exceptions;

namespace Cart.Domain.Entities
{   

    public class CartEntity
    {
        public Guid Id { get; set; }
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal TotalPrice { get; private set; }
        public decimal Discount { get; private set; }
        public CartStatus Status { get; private set; } = CartStatus.Open;

        public void AddItem(CartItem item)
        {
            if (Items.Count >= 20)
                throw new DomainException("Cart limit exceeded");

            Items.Add(item);
            Recalculate();
        }

        public void RemoveItem(Guid productId)
        {
            Items.RemoveAll(x => x.ProductId == productId);
            Recalculate();
        }

        public void Checkout()
        {
            Status = CartStatus.Closed;
        }

        private void Recalculate()
        {
            var subtotal = Items.Sum(x => x.Price);
            Discount = Items.Count > 10 ? subtotal * 0.10m : 0;
            TotalPrice = subtotal - Discount;
        }
    }

    
}