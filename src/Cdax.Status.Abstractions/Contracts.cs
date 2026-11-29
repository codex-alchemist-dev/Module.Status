namespace Cdax.Status;

// Contracts only: no providers, no host, no storage, no clock. Records carry no secrets. Plain text from outside is data (see StatusText.Clean).

/// <summary>The four health words. Plain strings, because they cross the wire and JSON views unchanged.</summary>
public static class HealthState
{
    /// <summary>Everything the check looks at is within its limits.</summary>
    public const string Healthy = "healthy";

    /// <summary>Working, but with a known problem (slow, limited, partly failing).</summary>
    public const string Degraded = "degraded";

    /// <summary>The check has found a hard failure.</summary>
    public const string Failing = "failing";

    /// <summary>No reading is available, or the reading is too old to trust.</summary>
    public const string Unknown = "unknown";

    /// <summary>True for the four health words. Any other text is not a health state.</summary>
    /// <param name="state">The text to test. Null is not a state.</param>
    /// <returns>True when <paramref name="state"/> is one of the four words, compared exactly.</returns>
    public static bool IsKnown(string? state) =>
        state is Healthy or Degraded or Failing or Unknown;
}

/// <summary>One named check with its state and an optional short detail.</summary>
/// <param name="Name">The check's name, for example <c>database</c>. Plain text.</param>
/// <param name="State">A <see cref="HealthState"/> word.</param>
/// <param name="Detail">A short, secret-free sentence, or null. Never exception text or connection strings.</param>
public sealed record HealthCheck(string Name, string State, string? Detail);

/// <summary>Overall health as one word, plus the checks behind it.</summary>
/// <param name="State">The overall <see cref="HealthState"/> word.</param>
/// <param name="Checks">The checks that produced <paramref name="State"/>.</param>
public sealed record HealthSummary(string State, IReadOnlyList<HealthCheck> Checks)
{
    /// <summary>The summary for no checks at all: unknown, never a made-up healthy.</summary>
    public static HealthSummary Unknown { get; } = new(HealthState.Unknown, []);
}

/// <summary>A named backlog size, for example a job or mail queue.</summary>
/// <param name="Name">The queue's name. Plain text.</param>
/// <param name="Depth">The number of waiting items. Zero or more.</param>
public sealed record QueueDepth(string Name, long Depth);

/// <summary>
/// The status view a host shows and a status client reads. <paramref name="Queues"/> and <paramref name="Health"/> trail with
/// defaults so that older sources keep compiling.
/// </summary>
/// <param name="DisplayName">The name the host shows. Plain text.</param>
/// <param name="Version">The host's version text. Plain text.</param>
/// <param name="Codename">An optional release name, or null.</param>
/// <param name="StartedAt">When the host started, in UTC or with an offset.</param>
/// <param name="UptimeSeconds">Seconds since <paramref name="StartedAt"/>. Negative values render as zero.</param>
/// <param name="InfoLines">Free text lines shown under the details heading.</param>
/// <param name="Queues">Queue depths, or null when none were reported.</param>
/// <param name="Health">The overall health, or null when none was reported (rendered as unknown).</param>
public sealed record StatusView(
    string DisplayName,
    string Version,
    string? Codename,
    DateTimeOffset StartedAt,
    long UptimeSeconds,
    IReadOnlyList<string> InfoLines,
    IReadOnlyList<QueueDepth>? Queues = null,
    HealthSummary? Health = null);

/// <summary>Contributes health checks to a status view. A host may register several.</summary>
public interface IHealthSource
{
    /// <summary>Reads the current checks. Must not throw for an ordinary failure: report it as a failing check instead.</summary>
    /// <param name="ct">Cancels the read.</param>
    /// <returns>The checks this source contributes. May be empty.</returns>
    Task<IReadOnlyList<HealthCheck>> GetAsync(CancellationToken ct = default);
}

/// <summary>Contributes queue depths to a status view. A host may register several.</summary>
public interface IQueueDepthSource
{
    /// <summary>Reads the current queue depths.</summary>
    /// <param name="ct">Cancels the read.</param>
    /// <returns>The queues this source contributes. May be empty.</returns>
    Task<IReadOnlyList<QueueDepth>> GetAsync(CancellationToken ct = default);
}
