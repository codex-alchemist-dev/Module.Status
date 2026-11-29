using Module.Status;

// A small consumer with no host: it builds a status view from plain values and prints it.
var checks = new List<HealthCheck>
{
    new("database", HealthState.Healthy, null),
    new("queue", HealthState.Degraded, "backlog growing"),
};

var view = new StatusView(
    DisplayName: "Sample worker",
    Version: "0.1.0",
    Codename: null,
    StartedAt: DateTimeOffset.UtcNow.AddHours(-2),
    UptimeSeconds: 7200,
    InfoLines: ["runtime: .NET 11"],
    Queues: [new QueueDepth("jobs", 4)],
    Health: HealthRollup.Summarize(checks));

Console.Write(StatusText.Render(view, "Host"));
