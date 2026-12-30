using System.Text.Json.Serialization;
using DeCloud.Shared.Models;

namespace DeCloud.Shared.Contracts;

/// <summary>
/// What a node does to bring one running VM to a newer version of its template: the scripts run
/// inside the VM, one after the other. Then the orchestrator has the VM restarted, and the node
/// checks its services anew.
/// </summary>
/// <param name="Id">
/// New for every try. The VM itself keeps under this id how far it is, so an upgrade goes on
/// where it was when the node agent restarts.
/// </param>
/// <param name="Steps">The oldest version first.</param>
/// <param name="Artifacts">Files that the scripts fetch from the node.</param>
/// <param name="Services">What the VM offers in the new version, and how to see that it is ready.</param>
/// <param name="ServicesBefore">What it offers now, for when the new version doesn't get ready.</param>
public sealed record VmUpgradeJob(
    string Id, List<VmUpgradeStep> Steps, List<TemplateArtifact> Artifacts,
    List<VmServiceDefinition> Services, List<VmServiceDefinition> ServicesBefore);

/// <param name="Version">The name that the author gave the version that the script leads to.</param>
/// <param name="Script">Runs as root. If it doesn't end with 0, the upgrade has failed.</param>
public sealed record VmUpgradeStep(string Version, string Script);

/// <summary>How far an upgrade is, reported with every heartbeat.</summary>
/// <param name="Version">The version whose script runs, or ran last.</param>
/// <param name="Output">If it failed: the last lines that the script wrote, or which service isn't ready.</param>
public sealed record VmUpgradeReport(string Id, VmUpgradeState State, string? Version = null, string? Output = null);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum VmUpgradeState
{
    /// <summary>The scripts run.</summary>
    Running,
    /// <summary>All scripts are done, and the VM hasn't been restarted since.</summary>
    ScriptsDone,
    /// <summary>The VM was restarted, and its services are being checked.</summary>
    Checking,
    /// <summary>Every service of the new version is ready.</summary>
    Ready,
    Failed
}
