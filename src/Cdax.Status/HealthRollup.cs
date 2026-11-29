namespace Cdax.Status;

/// <summary>Combines check states into one overall state. Pure: the same input always gives the same output.</summary>
public static class HealthRollup
{
    /// <summary>
    /// Combines the checks into one summary. No checks gives <see cref="HealthState.Unknown"/>, never a made-up healthy.
    /// Any failing check makes the whole failing. Otherwise any degraded or unknown check makes it degraded. Otherwise it is healthy.
    /// </summary>
    /// <param name="checks">The checks to combine. Must not be null.</param>
    /// <returns>A summary holding the same checks, in the same order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="checks"/> is null.</exception>
    public static HealthSummary Summarize(IReadOnlyList<HealthCheck> checks)
    {
        ArgumentNullException.ThrowIfNull(checks);
        if (checks.Count == 0)
        {
            return HealthSummary.Unknown;
        }

        var state = checks.Any(c => c.State == HealthState.Failing) ? HealthState.Failing
            : checks.Any(c => c.State is HealthState.Degraded or HealthState.Unknown) ? HealthState.Degraded
            : HealthState.Healthy;
        return new HealthSummary(state, checks);
    }
}
