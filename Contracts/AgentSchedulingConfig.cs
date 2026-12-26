// DeCloud.Shared/Contracts/AgentSchedulingConfig.cs
using DeCloud.Shared.Enums;

namespace DeCloud.Shared.Contracts;

/// <summary>
/// Per-tier scheduling parameters shared between orchestrator and node agent.
/// </summary>
public class TierConfiguration
{
    public int MinimumBenchmark { get; set; }
    /// <summary>CPU overcommit ratio (e.g. 4.0 for Burstable).</summary>
    public double CpuOvercommitRatio { get; set; }
    public double StorageOvercommitRatio { get; set; }
    public decimal PriceMultiplier { get; set; }
    public string Description { get; set; } = string.Empty;
    public string TargetUseCase { get; set; } = string.Empty;
}

/// <summary>
/// Interpretation of <see cref="TierConfiguration"/> shared by orchestrator and
/// node agent. This lives beside the type, not in either project, because both
/// sides must compute tier cost identically: the orchestrator decides what fits
/// on a node, the node enforces it via cgroup shares and reports capacity back.
/// A second implementation drifted once already — the node's copy dropped a
/// (double) cast, so integer division collapsed Balanced to Burstable and
/// under-weighted Standard by 20% while the orchestrator scheduled against the
/// correct values.
/// </summary>
public static class TierConfigurationExtensions
{
    /// <summary>
    /// Points required per vCPU for a tier.
    /// Formula: (MinimumBenchmark / BaselineBenchmark) × (BaselineOvercommit / TierOvercommit)
    /// </summary>
    public static double GetPointsPerVCpu(
        this TierConfiguration tierConfig,
        int baselineBenchmark,
        double baselineOvercommitRatio)
    {
        if (baselineBenchmark <= 0)
            throw new ArgumentException("Baseline benchmark must be positive", nameof(baselineBenchmark));

        if (baselineOvercommitRatio <= 0)
            throw new ArgumentException("Baseline overcommit ratio must be positive", nameof(baselineOvercommitRatio));

        return ((double)tierConfig.MinimumBenchmark / baselineBenchmark) *
               (baselineOvercommitRatio / tierConfig.CpuOvercommitRatio);
    }
}

/// <summary>
/// Lightweight scheduling configuration pushed from orchestrator → node agent.
/// Contains only the fields the node agent needs for CPU quota calculations.
/// The orchestrator's full <c>SchedulingConfig</c> (MongoDB document) stays
/// in <c>Orchestrator.Models</c>; this projection lives in Shared.
/// </summary>
public class AgentSchedulingConfig
{
    /// <summary>Monotonic version for change detection.</summary>
    public int Version { get; set; }
    /// <summary>Baseline benchmark score (e.g. 1000 for Intel i3-10100).</summary>
    public int BaselineBenchmark { get; set; } = 1000;
    /// <summary>Burstable tier CPU overcommit ratio.</summary>
    public double BaselineOvercommitRatio { get; set; } = 4.0;
    /// <summary>Maximum performance multiplier cap.</summary>
    public double MaxPerformanceMultiplier { get; set; } = 20.0;
    /// <summary>Per-tier configuration used by node agent for quota enforcement.</summary>
    public Dictionary<QualityTier, TierConfiguration> Tiers { get; set; } = new();
    /// <summary>
    /// Memory (MB) that must stay free on the host after a new VM gets its share.
    /// The scheduler and the node check the same margin. The default is used while
    /// an older orchestrator doesn't send it.
    /// </summary>
    public long MinFreeMemoryMb { get; set; } = 256;
    public DateTime UpdatedAt { get; set; }
}