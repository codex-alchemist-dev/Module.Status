using Module.Status;

namespace Module.Status.Tests;

public sealed class HealthRollupTests
{
    private static HealthCheck Check(string state) => new("check-" + state, state, null);

    [Fact]
    public void No_checks_is_unknown_never_healthy()
    {
        var s = HealthRollup.Summarize([]);
        Assert.Equal(HealthState.Unknown, s.State);
        Assert.Empty(s.Checks);
    }

    [Fact]
    public void All_healthy_is_healthy()
    {
        var s = HealthRollup.Summarize([Check(HealthState.Healthy), Check(HealthState.Healthy)]);
        Assert.Equal(HealthState.Healthy, s.State);
    }

    [Theory]
    [InlineData(HealthState.Degraded)]
    [InlineData(HealthState.Unknown)]
    public void Any_degraded_or_unknown_check_degrades_the_whole(string state)
    {
        var s = HealthRollup.Summarize([Check(HealthState.Healthy), Check(state)]);
        Assert.Equal(HealthState.Degraded, s.State);
    }

    [Theory]
    [InlineData(HealthState.Degraded)]
    [InlineData(HealthState.Unknown)]
    [InlineData(HealthState.Healthy)]
    public void Any_failing_check_fails_the_whole_whatever_else_is_there(string other)
    {
        var s = HealthRollup.Summarize([Check(other), Check(HealthState.Failing)]);
        Assert.Equal(HealthState.Failing, s.State);
    }

    [Fact]
    public void Summary_keeps_the_checks_it_was_given()
    {
        var checks = new[] { Check(HealthState.Healthy), Check(HealthState.Degraded) };
        var s = HealthRollup.Summarize(checks);
        Assert.Equal(2, s.Checks.Count);
        Assert.Same(checks[1], s.Checks[1]);
    }

    [Fact]
    public void Null_input_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => HealthRollup.Summarize(null!));
    }
}
