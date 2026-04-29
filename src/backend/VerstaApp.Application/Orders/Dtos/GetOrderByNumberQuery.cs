namespace VerstaApp.Application.Orders.Dtos;

public sealed class GetOrderByNumberQuery
{
    public string Number { get; init; } = string.Empty;
}
