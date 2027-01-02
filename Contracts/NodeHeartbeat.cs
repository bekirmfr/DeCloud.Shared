// DeCloud.Shared/Contracts/NodeHeartbeat.cs
using DeCloud.Shared.Models;

namespace DeCloud.Shared.Contracts;

/// <summary>
/// Heartbeat body sent from node agent → orchestrator.
/// POST /api/nodes/{id}/heartbeat
///
/// Defined in Shared so the node agent constructs a typed object
/// and the orchestrator deserialises the same type — no anonymous
/// object projection, no silent field-name drift.
/// </summary>
public record NodeHeartbeat(
    string NodeId,
    NodeMetrics Metrics,
    int SchedulingConfigVersion,
    List<HeartbeatVmInfo>? ActiveVms = null,
    CgnatNodeInfo? CgnatInfo = null,
    Dictionary<string, string?>? SystemVmBinaryVersions = null,
    Dictionary<string, int>? ObligationStateVersions = null,
    Dictionary<string, string>? ObligationHealth = null,
    Dictionary<string, int>? SystemTemplateVersions = null,
    string? AgentVersion = null,
    string? SettingsHash = null,
    // When the agent read the VM list in ActiveVms (node clock, UTC). A VM the
    // node created after this moment cannot be in the list, so the orchestrator
    // must not treat its absence as "gone". Compared only with other node-clock
    // times (CommandAcknowledgment.CompletedAt). Null from older agents.
    DateTime? VmsListedAt = null,
    // The agent's HTTPS port for the orchestrator's calls, and its self-signed
    // certificate (base64 DER). The orchestrator pins exactly this certificate:
    // it arrives in a heartbeat the node signed in for, so nobody on the path
    // can swap it. Null from older agents, which still serve plain HTTP.
    int? AgentTlsPort = null,
    string? AgentTlsCertificate = null,
    // Roles whose system VM runs an older version than the one the node has
    // received. The operator updates them while the node is logged out. Null
    // from older agents.
    List<string>? SystemVmUpdatesWaiting = null,
    // The agent understands a VmSize in a StartVm command. An older one would
    // start the VM with its old size and say nothing.
    bool CanChangeVmSize = false,
    // The agent sets up private lines between VMs (NodeHeartbeatResponse.VmLines).
    bool CanConnectVms = false,
    // The agent opens encrypted copies when it builds a VM from them. An older one would
    // write the blocks to the disk as they are.
    bool CanOpenCopies = false,
    // The agent brings VMs to a newer version of their template (NodeHeartbeatResponse.VmUpgrades).
    bool CanUpgradeVms = false
);

/// <summary>
/// Per-node performance snapshot carried in every heartbeat.
/// </summary>
public class NodeMetrics
{
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public double CpuUsagePercent { get; set; }
    public double MemoryUsagePercent { get; set; }
    public double StorageUsagePercent { get; set; }
    public double NetworkInMbps { get; set; }
    public double NetworkOutMbps { get; set; }
    public int ActiveVmCount { get; set; }
    public double LoadAverage { get; set; }

    /// <summary>
    /// Memory that is really free on the host right now, with everything counted
    /// that runs there, not only VMs. Null from older agents, or if the node
    /// couldn't read it.
    /// </summary>
    public long? HostFreeMemoryBytes { get; set; }

    /// <summary>
    /// Disk space that VMs can really still get on this node, whoever uses the rest.
    /// Null from older agents, or if the node couldn't read it.
    /// </summary>
    public long? HostFreeStorageBytes { get; set; }

    /// <summary>How long programs on the host wait for CPU, memory and disk. Null
    /// from older agents and from kernels that don't offer it.</summary>
    public HostPressure? Pressure { get; set; }
}

/// <summary>
/// Linux pressure stall information (/proc/pressure), as the share of the last
/// minute (0-100). "Some": at least one program had to wait. "Full": every
/// program that wanted to run had to wait, so nothing got done.
/// </summary>
public class HostPressure
{
    public double CpuSome { get; set; }
    public double MemorySome { get; set; }
    public double MemoryFull { get; set; }
    public double IoSome { get; set; }
    public double IoFull { get; set; }
}

/// <summary>
/// Compact VM snapshot included in each heartbeat.
/// The orchestrator uses this to adopt autonomously-created system VMs
/// and detect VMs running on the wrong node.
/// </summary>
public class HeartbeatVmInfo
{
    public required string VmId { get; set; }
    public required string Name { get; set; }
    public required string Category { get; set; }
    /// <summary>VM role type string — used by orchestrator to adopt system VMs.</summary>
    public required string Role { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    /// <summary>"Running", "Stopped", "Deleted", etc. — string to survive future VmState additions.</summary>
    public string State { get; set; } = string.Empty;
    /// <summary>Binary version from /diagnostics. Non-null only for running Dht/BlockStore VMs.</summary>
    public string? BinaryVersion { get; set; }
    public bool IsIpAssigned { get; set; }
    public string? IpAddress { get; set; }
    public string? MacAddress { get; set; }
    public int? SshPort { get; set; } = 2222;
    public int? VncPort { get; set; }
    public int VirtualCpuCores { get; set; }
    public int QualityTier { get; set; }
    public int ComputePointCost { get; set; }
    public long? MemoryBytes { get; set; }
    public long? DiskBytes { get; set; }
    /// <summary>GPU access mode: 0=None, 1=Passthrough, 2=Proxied.</summary>
    public int GpuMode { get; set; }
    public long? GpuVramBytes { get; set; }
    public string? ImageId { get; set; }
    /// <summary>
    /// HTTPS URL the base image was downloaded from. Reported so the
    /// orchestrator can detect drift between what it told the node to use
    /// and what the node actually used.
    /// </summary>
    public string? BaseImageUrl { get; set; }
    /// <summary>
    /// SHA256 of the cached base image bytes (lowercase hex, 64 chars).
    /// Adopted by the orchestrator on first non-empty heartbeat so future
    /// migration dispatches carry the authoritative hash. A non-empty
    /// mismatch against the orchestrator's recorded hash is a tamper signal
    /// surfaced as a warning by SyncVmStateFromHeartbeatAsync.
    /// </summary>
    public string? BaseImageHash { get; set; }
    public DateTime? StartedAt { get; set; }
    /// <summary>
    /// Only for a moving VM that is shut down: the version that has its disk as it is now.
    /// </summary>
    public int? StoppedVersion { get; set; }
    /// <summary>Null for a VM without private lines, and from older agents.</summary>
    public VmLinesReport? Lines { get; set; }

    /// <summary>How far the VM's upgrade is. Null while it has none, or nobody has looked yet.</summary>
    public VmUpgradeReport? Upgrade { get; set; }

    /// <summary>
    /// How much of the disk is here while the VM is created from a snapshot or from a copy.
    /// Null otherwise, and from older agents.
    /// </summary>
    public DiskBuildReport? DiskBuild { get; set; }
    public List<HeartbeatServiceInfo>? Services { get; set; }
}

/// <summary>How many of the disk's blocks (1 MB each) are written, of how many.</summary>
public sealed record DiskBuildReport(int Done, int Total);

/// <summary>
/// Per-service readiness status carried inside HeartbeatVmInfo.
/// </summary>
public class HeartbeatServiceInfo
{
    public string Name { get; set; } = string.Empty;
    public int? Port { get; set; }
    public string? Protocol { get; set; }
    /// <summary>Pending | Checking | Ready | TimedOut | Failed</summary>
    public string Status { get; set; } = "Pending";
    public string? StatusMessage { get; set; }
    public DateTime? ReadyAt { get; set; }
}