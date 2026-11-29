using Module.Status;

namespace Module.Status.Tests;

public sealed class StatusTextTests
{
    private static readonly StatusView _view = new(
        "Example", "0.1.0+a1b2c3d", null, new DateTimeOffset(2026, 11, 22, 10, 0, 0, TimeSpan.Zero), 93784,
        ["os: Linux", "service host: systemd"],
        [new QueueDepth("jobs", 3), new QueueDepth("mail", 0)],
        new HealthSummary("degraded", [new HealthCheck("db", "healthy", null), new HealthCheck("mail", "degraded", "slow sends")]));

    [Fact]
    public void Snapshot_of_the_status_text()
    {
        const string expected = """
            Example  0.1.0+a1b2c3d
            ======================
            Up        1d 2h 3m
            Started   2026-11-22 10:00 UTC
            Health    degraded
              healthy  db
              degraded mail: slow sends

            Queues
              jobs  3
              mail  0

            Providers and host
              os: Linux
              service host: systemd
            """;
        Assert.Equal(expected.ReplaceLineEndings("\n") + "\n", StatusText.Render(_view, "Providers and host").ReplaceLineEndings("\n"));
    }

    [Fact]
    public void Default_heading_is_Details()
    {
        Assert.Contains("\nDetails\n  os: Linux", StatusText.Render(_view));
    }

    [Fact]
    public void Codename_is_shown_in_quotes()
    {
        var text = StatusText.Render(_view with { Codename = "Zuhal" });
        Assert.Contains("Example  0.1.0+a1b2c3d \"Zuhal\"", text);
    }

    [Fact]
    public void Missing_queues_and_health_say_so_instead_of_inventing_values()
    {
        var text = StatusText.Render(_view with { Queues = null, Health = null });
        Assert.Contains("Health    unknown", text);
        Assert.Contains("none reported", text);
    }

    [Fact]
    public void Escape_sequences_in_text_are_neutralised()
    {
        var text = StatusText.Render(_view with { InfoLines = ["\u001b[2Jwipe"] });
        Assert.DoesNotContain('\u001b', text);
        Assert.Contains("?[2Jwipe", text);
    }

    [Theory]
    [InlineData(0, "0m 0s")]
    [InlineData(-5, "0m 0s")]
    [InlineData(65, "1m 5s")]
    [InlineData(3723, "1h 2m")]
    [InlineData(93784, "1d 2h 3m")]
    public void Uptime_formats_seconds(long seconds, string expected) =>
        Assert.Equal(expected, StatusText.Uptime(seconds));

    [Fact]
    public void Clean_leaves_plain_text_alone_and_handles_null()
    {
        Assert.Equal("plain text", StatusText.Clean("plain text"));
        Assert.Equal(string.Empty, StatusText.Clean(null));
    }
}
