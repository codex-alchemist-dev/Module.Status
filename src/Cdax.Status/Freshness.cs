namespace Cdax.Status;

/// <summary>
/// Staleness rule for status snapshots: a reading past its <c>validUntil</c> time is no longer evidence of health, so it is
/// shown as <see cref="HealthState.Unknown"/> and never as healthy. Pure: the caller supplies the clock.
/// </summary>
public static class Freshness
{
    /// <summary>True when <paramref name="now"/> is after <paramref name="validUntil"/>.</summary>
    public static bool IsStale(DateTimeOffset validUntil, DateTimeOffset now) => now > validUntil;

    /// <summary>
    /// Returns <paramref name="state"/> while the reading is still valid, and <see cref="HealthState.Unknown"/> once it is stale.
    /// </summary>
    /// <param name="state">A <see cref="HealthState"/> word from the reading.</param>
    /// <param name="validUntil">The time after which the reading must not be trusted.</param>
    /// <param name="now">The current time, supplied by the caller.</param>
    public static string Effective(string state, DateTimeOffset validUntil, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(state);
        return IsStale(validUntil, now) ? HealthState.Unknown : state;
    }
}
