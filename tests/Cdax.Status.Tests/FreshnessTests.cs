using Cdax.Status;

namespace Cdax.Status.Tests;

public sealed class FreshnessTests
{
    private static readonly DateTimeOffset _validUntil = new(2026, 11, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_reading_at_its_valid_until_time_is_still_fresh()
    {
        Assert.False(Freshness.IsStale(_validUntil, _validUntil));
    }

    [Fact]
    public void A_reading_after_its_valid_until_time_is_stale()
    {
        Assert.True(Freshness.IsStale(_validUntil, _validUntil.AddSeconds(1)));
    }

    [Fact]
    public void Fresh_reading_keeps_its_state()
    {
        Assert.Equal(HealthState.Failing, Freshness.Effective(HealthState.Failing, _validUntil, _validUntil.AddMinutes(-1)));
    }

    [Fact]
    public void Stale_reading_is_shown_as_unknown_never_as_healthy()
    {
        Assert.Equal(HealthState.Unknown, Freshness.Effective(HealthState.Healthy, _validUntil, _validUntil.AddMinutes(5)));
    }

    [Fact]
    public void Null_state_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => Freshness.Effective(null!, _validUntil, _validUntil));
    }

    [Theory]
    [InlineData("healthy", true)]
    [InlineData("degraded", true)]
    [InlineData("failing", true)]
    [InlineData("unknown", true)]
    [InlineData("Healthy", false)]
    [InlineData("green", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsKnown_accepts_only_the_four_exact_words(string? state, bool expected)
    {
        Assert.Equal(expected, HealthState.IsKnown(state));
    }

    [Fact]
    public void Empty_summary_is_the_shared_unknown_value()
    {
        Assert.Same(HealthSummary.Unknown, HealthRollup.Summarize([]));
    }
}
