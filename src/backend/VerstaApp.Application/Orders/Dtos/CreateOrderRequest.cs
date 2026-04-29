namespace VerstaApp.Application.Orders.Dtos;

public sealed class CreateOrderRequest
{
    public string SenderCity { get; init; } = string.Empty;
    public string SenderAddress { get; init; } = string.Empty;
    public string ReceiverCity { get; init; } = string.Empty;
    public string ReceiverAddress { get; init; } = string.Empty;
    public decimal WeightKg { get; init; }
    public DateOnly PickupDate { get; init; }
}
