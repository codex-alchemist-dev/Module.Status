# Module.Status

Health and status vocabulary for .NET hosts: named health checks, one overall state, a staleness rule, queue depths, and a plain-text status view. Part of the CDAX shared libraries (`Cdax.*` namespaces). No providers: a host supplies its own data sources.

- Targets: .NET 10 (LTS) and .NET 11 (stable). .NET 12 (preview) is built when the preview SDK is present (`IncludeNet12=true`), as an advisory CI job. The repository `global.json` pins the .NET 11 SDK.
- Dependencies: none. The library uses only the .NET base library.
- Licence: AGPL-3.0-only (see `LICENSE`). Copyright The Bazaar Authors.

## Packages

| Package | Contents |
|---|---|
| `Cdax.Status.Abstractions` | Contracts: `HealthState`, `HealthCheck`, `HealthSummary`, `QueueDepth`, `StatusView`, `IHealthSource`, `IQueueDepthSource` |
| `Cdax.Status` | Logic: `HealthRollup.Summarize`, `Freshness`, `StatusText.Render` (plain text) |

Install with `dotnet add package Cdax.Status` (it brings `Cdax.Status.Abstractions`).

## Usage

Combine checks into an overall state:

```csharp
using Cdax.Status;

var checks = new List<HealthCheck>
{
    new("database", HealthState.Healthy, null),
    new("queue", HealthState.Degraded, "backlog growing"),
};

HealthSummary summary = HealthRollup.Summarize(checks);
// summary.State == HealthState.Degraded
```

The rule: no checks gives `unknown`, never `healthy`. Any `failing` check makes the whole `failing`. Otherwise any `degraded` or `unknown` check makes it `degraded`. Otherwise it is `healthy`.

Do not show an old reading as current. A reading past its valid-until time becomes `unknown`:

```csharp
string shown = Freshness.Effective(summary.State, validUntil: DateTimeOffset.UtcNow.AddSeconds(30), now: DateTimeOffset.UtcNow);
```

Render a status view as plain text:

```csharp
var view = new StatusView(
    DisplayName: "Ledger service",
    Version: "1.2.0",
    Codename: null,
    StartedAt: DateTimeOffset.UtcNow.AddHours(-2),
    UptimeSeconds: 7200,
    InfoLines: ["runtime: .NET 11"],
    Queues: [new QueueDepth("jobs", 4)],
    Health: summary);

Console.Write(StatusText.Render(view, infoHeading: "Host"));
```

`StatusText` replaces control characters in any text from outside with `?`, so server text cannot move the cursor or recolour a terminal.

Let a host collect its checks from several places:

```csharp
public sealed class DatabaseHealth : IHealthSource
{
    public Task<IReadOnlyList<HealthCheck>> GetAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<HealthCheck>>([new HealthCheck("database", HealthState.Healthy, null)]);
}
```

A source should report an ordinary failure as a `failing` check, not as a thrown exception. Exception text must not reach `Detail`.

## Scope

In the library:

- Contracts and pure logic only, with no storage, transport, clock or DI container. Pass the time in.
- Freshness rule for readings (stale means unknown).

Not in the library, by design:

- Any data reader (database, queue, gateway, group chat) or host check with its own thresholds.
- HTTP endpoints, authentication, JSON envelopes and service hosting.
- A service-collection adapter. The core works without a container.
- Public status pages, incident publishing and component uptime. Those are design items in the consuming programs and are not decided here.

## Build and test

```
dotnet build Cdax.Status.slnx -c Release
dotnet test tests/Cdax.Status.Tests -c Release
dotnet format Cdax.Status.slnx --verify-no-changes
```

Public types have XML documentation, and missing documentation is an error in the library projects (CS1591).
