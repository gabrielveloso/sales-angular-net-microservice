namespace BuildingBlocks.Contracts.Products;

public record ProductUpdatedIntegrationEvent(
    Guid Id,
    string Name,
    decimal Price,
    string Description,
    string Category);
