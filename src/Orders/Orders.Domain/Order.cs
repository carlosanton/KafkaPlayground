namespace Orders.Domain;

public sealed record Order(Guid Id, Guid CustomerId, IReadOnlyList<OrderLine> Lines, OrderStatus Status);
