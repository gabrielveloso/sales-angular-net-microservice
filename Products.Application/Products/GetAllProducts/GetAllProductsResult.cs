namespace Products.Application.Products.GetAllProducts
{
    public record GetAllProductsResult(IEnumerable<ProductDto> Products);

    public record ProductDto(
        Guid Id,
        string Name,
        decimal Price,
        string Description,
        string Category
    );
}