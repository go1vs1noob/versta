namespace VerstaApp.Tests.Common;

public sealed class TestTimeProvider : TimeProvider
{
    private readonly DateTimeOffset _now;

    public TestTimeProvider(DateTimeOffset now)
    {
        _now = now;
    }

    public override DateTimeOffset GetUtcNow()
    {
        return _now;
    }
}
