using System.Text.Json.Serialization;

namespace DeCloud.Shared.Models;

/// <summary>
/// The image of a VM's disk that its owner can download. The node that runs the VM makes
/// and keeps it; the orchestrator passes it on.
/// </summary>
public record VmExport
{
    public VmExportState State { get; init; }

    /// <summary>For the owner: why it failed.</summary>
    public string? Error { get; init; }

    // The rest only when it is ready.
    public long SizeBytes { get; init; }
    public string? Sha256 { get; init; }
    public DateTime? CreatedAt { get; init; }
    public DateTime? ExpiresAt { get; init; }

    /// <summary>
    /// Of the VM's network card. Its system can be set up for this card only, so another
    /// machine needs the same address, or it may start without a network.
    /// </summary>
    public string? MacAddress { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum VmExportState { None, Preparing, Ready, Failed }
