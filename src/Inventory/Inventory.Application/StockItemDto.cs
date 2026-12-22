namespace Inventory.Application;

public sealed record StockItemDto(Guid ProductId, int QuantityOnHand);
