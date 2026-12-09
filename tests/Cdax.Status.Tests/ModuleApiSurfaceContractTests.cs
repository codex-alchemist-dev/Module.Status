using System.Reflection;
using Cdax.Status;
using Cdax.Testing.ModuleContracts;

namespace Cdax.Status.Tests;

/// <summary>The Cdax.Status.Abstractions public API contract (doc 49 section 8).</summary>
public sealed class Cdax_Status_Abstractions_ApiContract : ModuleApiSurfaceContractTests
{
    protected override Assembly ModuleAssembly => typeof(HealthState).Assembly;

    protected override ModuleApiVersion ApiVersion => new(1, 0, 0);

    protected override string SnapshotPath => ModuleContractPaths.ApiSnapshot("Cdax.Status.Abstractions");
}
