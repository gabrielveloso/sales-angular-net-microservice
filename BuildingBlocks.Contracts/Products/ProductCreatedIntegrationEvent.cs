namespace BuildingBlocks.Contracts.Products;

public record ProductCreatedIntegrationEvent(
    Guid Id,
    string Name,
    decimal Price,
    string Description,
    string Category);
