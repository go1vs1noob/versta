namespace VerstaApp.Domain.Orders;

public static class OrderConstants
{
    public const int CityMaxLength = 100;
    public const int AddressMaxLength = 200;
    public const int NumberMaxLength = 16;

    public const decimal WeightMin = 0.01m;
    public const decimal WeightMax = 100_000m;
    public const int WeightPrecision = 10;
    public const int WeightScale = 2;
}
