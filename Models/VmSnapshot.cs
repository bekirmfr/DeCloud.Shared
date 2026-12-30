using System.Text.Json.Serialization;
using DeCloud.Shared.Contracts;

namespace DeCloud.Shared.Models;

/// <summary>
/// A VM's disk as it was once, which its owner keeps in the block stores. The lists name every
/// block and say where on the disk it belongs, so nothing else is needed to build the disk.
/// </summary>
public sealed record SnapshotSource
{
    public required string Id { get; init; }

    /// <summary>The blocks that hold the lists, by name.</summary>
    public required List<string> Lists { get; init; }
}

/// <summary>
/// How far a node is with a snapshot: taking it (its blocks go to the node's own block store),
/// or building the disk to go back to it. Gone when the node agent restarts.
/// </summary>
public record SnapshotWork
{
    public SnapshotWorkState State { get; init; }

    /// <summary>For the owner: why it failed.</summary>
    public string? Error { get; init; }

    public int BlocksDone { get; init; }

    /// <summary>Null before the disk was read once.</summary>
    public int? BlocksTotal { get; init; }

    // Only when a snapshot was taken:
    public DateTime? TakenAt { get; init; }
    public List<string>? Lists { get; init; }
    public CopyReaders Readers { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SnapshotWorkState { None, Working, Ready, Failed }
