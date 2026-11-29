namespace Module.Status;

/// <summary>Combines check states into one overall state. Pure: same input, same output.</summary>
public static class HealthRollup
{
    /// <summary>
    /// No checks means <c>unknown</c>, never a made-up <c>healthy</c>. Any failing check fails the whole; otherwise any
    /// degraded or unknown check degrades it; otherwise it is healthy.
    /// </summary>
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
