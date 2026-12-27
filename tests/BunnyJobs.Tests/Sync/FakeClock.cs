namespace BunnyJobs.Tests.Sync;

/// <summary>Reloj que solo avanza cuando el test lo indica.</summary>
public class FakeClock : TimeProvider
{
    public DateTimeOffset Now { get; set; } = TestOffers.Now;

    public override DateTimeOffset GetUtcNow() => Now;
}
