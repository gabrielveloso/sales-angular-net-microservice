namespace Products.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public string Description { get; private set; }
        public string Category { get; private set; }

        public Product(
            Guid id,
            string name,
            decimal price,
            string description,
            string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Description = description;
            Category = category;
        }
    }
}