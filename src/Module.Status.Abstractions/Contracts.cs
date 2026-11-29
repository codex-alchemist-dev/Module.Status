namespace Module.Status;

// Contracts only. No Bazaar, company, group-chat or agent vocabulary (doc 85 rule P-01). Records carry no secret.

/// <summary>The four health words. Plain strings, because they cross the wire and the JSON views unchanged.</summary>
public static class HealthState
{
    public const string Healthy = "healthy";
    public const string Degraded = "degraded";
    public const string Failing = "failing";
    public const string Unknown = "unknown";
}

/// <summary>One named check. <paramref name="State"/> is a <see cref="HealthState"/> word; <paramref name="Detail"/> is a short, secret-free sentence or null.</summary>
public sealed record HealthCheck(string Name, string State, string? Detail);

/// <summary>Overall health as one word plus the checks behind it.</summary>
public sealed record HealthSummary(string State, IReadOnlyList<HealthCheck> Checks)
{
    /// <summary>Returned when no check exists: unknown, never a made-up healthy.</summary>
    public static HealthSummary Unknown { get; } = new(HealthState.Unknown, []);
}

/// <summary>A named backlog size (for example a job or mail queue).</summary>
public sealed record QueueDepth(string Name, long Depth);

/// <summary>
/// The status view a host shows and a status client reads. <see cref="Queues"/> and <see cref="Health"/> trail with defaults
/// so that older sources keep compiling.
/// </summary>
public sealed record StatusView(
    string DisplayName,
    string Version,
    string? Codename,
    DateTimeOffset StartedAt,
    long UptimeSeconds,
    IReadOnlyList<string> InfoLines,
    IReadOnlyList<QueueDepth>? Queues = null,
    HealthSummary? Health = null);

/// <summary>Contributes health checks to a status view. Several sources may be registered.</summary>
public interface IHealthSource
{
    Task<IReadOnlyList<HealthCheck>> GetAsync(CancellationToken ct = default);
}

/// <summary>Contributes queue depths to a status view. Several sources may be registered.</summary>
public interface IQueueDepthSource
{
    Task<IReadOnlyList<QueueDepth>> GetAsync(CancellationToken ct = default);
}
