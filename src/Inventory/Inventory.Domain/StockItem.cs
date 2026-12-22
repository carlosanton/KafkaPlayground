namespace Inventory.Domain;

public sealed record StockItem(Guid ProductId, int QuantityOnHand);
