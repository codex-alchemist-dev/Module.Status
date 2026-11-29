# Module.Status

Health and status vocabulary for .NET 11 hosts: named health checks, one overall state, queue depths, and a plain-text status view. Extracted from Bazaar (`codex-alchemist-dev/Bazaar`, `src/Bazaar.Server.WebAdmin.Abstractions`, `src/Bazaar.Server.Host/Composition/HostAdminStatusSource.cs`, `src/Bazaar.StatusTui`).

Licence: AGPL-3.0-only, copyright The Bazaar Authors (module exception applies to the public module API).

## Projects

| Project | Contents | Package references |
|---|---|---|
| `Module.Status.Abstractions` | `HealthState` words, `HealthCheck`, `HealthSummary`, `QueueDepth`, `StatusView`, `IHealthSource`, `IQueueDepthSource` | none |
| `Module.Status` | `HealthRollup.Summarize` (overall state), `StatusText.Render` / `Uptime` / `Clean` (plain text) | none |
| `tests/Module.Status.Tests` | xUnit v3 tests, in-memory only | `xunit.v3.mtp-v2` (test host) |
| `samples/Module.Status.Sample` | console consumer that references only the library | none |

## Rules the library keeps

- **Rollup.** No checks is `unknown`, never `healthy`. Any `failing` check makes the whole `failing`. Otherwise any `degraded` or `unknown` check makes it `degraded`. Otherwise `healthy`.
- **Text is data.** `StatusText.Clean` turns control characters into `?`, so text from outside cannot move the cursor or recolour a terminal.
- **No secrets.** Records carry names, states, counts and short details. Callers must keep exception text and connection details out of `Detail`.

## Stays in the host (providers)

These are not part of the library:

- Anything that reads a database, a queue, a gateway or a group chat log (for example Bazaar's `PostgresStatusFactsSource`).
- Host-specific checks such as "agents", "gateway" and "gc-log" with their thresholds.
- HTTP endpoints, admin cookies and JSON envelopes (Bazaar's `StatusEndpoints`, `StatusClient`, `StatusJson`).

## Not extracted yet

- Stale-snapshot rule ("stale means unknown", Bazaar doc 77 section 7.2). Doc 77 is PROPOSED, so it is not in this library.
- An `AddModuleStatus` service-collection adapter (doc 85 rule P-04). The core works without a container.

## Build

Targets .NET 11 only. The SDK is pinned in `global.json`. Central package management is on, and warnings are errors.

```
dotnet build Module.Status.slnx -c Release
dotnet test tests/Module.Status.Tests -c Release
dotnet format Module.Status.slnx --verify-no-changes
```

`CA1716` is off for the library because the namespace root `Module` is a VB keyword. The name is the owner's choice. `CA1707` is off for the tests only, because test names are sentences with underscores.
