namespace Orders.Application;

public sealed record OrderDto(Guid Id, Guid CustomerId, IReadOnlyList<OrderLineDto> Lines, string Status);

public sealed record OrderLineDto(Guid ProductId, int Quantity);
