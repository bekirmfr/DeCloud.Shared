namespace DeCloud.Shared.Models;

/// <summary>
/// What a VM has of its node. In a StartVm command: change the VM to this size before it is
/// started. If it doesn't start, it gets its old size back.
/// </summary>
public sealed record VmSize
{
    public int VirtualCpuCores { get; init; }
    public long MemoryBytes { get; init; }

    /// <summary>Never less than the VM's disk has: files could be lost.</summary>
    public long DiskBytes { get; init; }

    public int ComputePointCost { get; init; }
}
