namespace VerstaApp.Application.Orders.Dtos;

public sealed class OrderListItemDto
{
    public string Number { get; init; } = string.Empty;
    public string SenderCity { get; init; } = string.Empty;
    public string ReceiverCity { get; init; } = string.Empty;
    public decimal WeightKg { get; init; }
    public DateOnly PickupDate { get; init; }
}
