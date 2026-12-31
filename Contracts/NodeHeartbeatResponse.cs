// DeCloud.Shared/Contracts/NodeHeartbeatResponse.cs
using DeCloud.Shared.Models;

namespace DeCloud.Shared.Contracts;

/// <summary>
/// Orchestrator response to a node heartbeat.
/// POST /api/nodes/{id}/heartbeat → 200 OK with this as the data envelope payload.
///
/// Defined in Shared so the node agent deserialises a typed object
/// instead of navigating a JsonDocument tree — eliminates the class of
/// silent property-name mismatch bugs.
/// </summary>
public record NodeHeartbeatResponse(
    bool Acknowledged,
    List<NodeCommand>? PendingCommands,
    AgentSchedulingConfig? SchedulingConfig,
    CgnatNodeInfo? CgnatInfo,
    /// <summary>
    /// VM IDs the node is running that it should NOT be running.
    /// Node agent must destroy these immediately.
    /// </summary>
    List<string>? InvalidVmIds = null,
    /// <summary>
    /// Role names where the orchestrator has a higher StateVersion than the node
    /// reported. Node must pull each role's state via GET /api/nodes/me/obligations/{role}/state.
    /// </summary>
    List<string>? ObligationStatesPending = null,
    /// <summary>
    /// Role names where the orchestrator has a higher template revision.
    /// Node must pull via GET /api/nodes/me/system-templates/{role}.
    /// </summary>
    List<string>? SystemTemplatesPending = null,
    SettingsDriftInfo? SettingsDrift = null,
    bool SchedulingReady = false,
    /// <summary>
    /// VM IDs on this node the orchestrator has administratively held (ComplianceHold).
    /// Informational — the node surfaces these on its dashboard and must NOT start,
    /// stop, or delete them; the orchestrator enforces the hold.
    /// </summary>
    List<string>? HeldVmIds = null,
    /// <summary>
    /// This node's key: the orchestrator sends it in X-DeCloud-Agent-Key on every
    /// call to the node's agent API (and its Caddy on tenant web traffic), and the
    /// agent accepts network calls only with it. Derived from the node's current
    /// registration, so it changes when the node registers again. Sent on every
    /// heartbeat, so a node learns it without registering again.
    /// </summary>
    string? AgentKey = null,
    /// <summary>
    /// VMs on this node that are moving to another one. The node copies each of them, also
    /// one without copies, and once it is shut down makes a last version of its disk
    /// (<see cref="HeartbeatVmInfo.StoppedVersion"/>). It keeps the VM until told otherwise.
    /// </summary>
    List<string>? MovingVmIds = null,
    /// <summary>
    /// By VM id, the private lines of the VMs on this node. Null from an older orchestrator:
    /// leave everything as it is.
    /// </summary>
    Dictionary<string, VmLines>? VmLines = null,
    /// <summary>
    /// By VM id, the id of the upgrade that the VM is in. The node fetches what to do once:
    /// GET /api/nodes/me/vms/{vmId}/upgrade (<see cref="VmUpgradeJob"/>).
    /// </summary>
    Dictionary<string, string>? VmUpgrades = null,
    /// <summary>How to share the node's line. Null from an older orchestrator: leave everything as it is.</summary>
    NodeNetwork? Network = null
);