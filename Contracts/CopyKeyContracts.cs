using System.Text.Json.Serialization;

namespace DeCloud.Shared.Contracts;

/// <summary>Who can read the copies of a VM's disk. The node says it with every version.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CopyReaders
{
    /// <summary>Not encrypted: every node that keeps them.</summary>
    Holders,
    Orchestrator,
    OrchestratorAndOwner,
}

/// <summary>
/// Who the key of a VM's copies is to be locked for: public keys for
/// <see cref="Utils.CopyKeyLock"/>. Answer of GET /api/nodes/me/vms/{vmId}/copy-locks.
/// </summary>
/// <param name="Owner">Null until the VM's owner has signed once on the website.</param>
public sealed record CopyLocks(byte[] Orchestrator, byte[]? Owner);

/// <summary>A copy key, locked, as it stands in every block that it encrypts.</summary>
/// <param name="KeyId">See <see cref="Utils.CopyKeyLock.IdOf"/>.</param>
public sealed record LockedCopyKey(byte[] KeyId, byte[] Orchestrator, byte[]? Owner);

/// <summary>An opened copy key.</summary>
/// <param name="ByOwner">The orchestrator couldn't open it, the VM's owner did.</param>
public sealed record CopyKey(byte[] Key, bool ByOwner);
