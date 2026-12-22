namespace Orders.Domain;

public sealed record OrderLine(Guid ProductId, int Quantity);
