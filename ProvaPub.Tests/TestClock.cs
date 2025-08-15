using System;
using ProvaPub.Services;

public sealed class TestClock : IClock
{
    private readonly DateTime _nowUtc;
    public TestClock(DateTime nowUtc)
        => _nowUtc = DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc);

    public DateTime UtcNow => _nowUtc;
}
