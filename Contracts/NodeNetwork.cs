namespace DeCloud.Shared.Contracts;

/// <summary>How a node shares its line among its VMs. In a heartbeat's answer.</summary>
/// <param name="DownloadBitsPerSecond">The node's line as the orchestrator measured it; null if it never was. Then there are only the VMs' own limits.</param>
/// <param name="UploadBitsPerSecond">The same in the other direction.</param>
/// <param name="Vms">The customers' VMs on this node, by id.</param>
public sealed record NodeNetwork(long? DownloadBitsPerSecond, long? UploadBitsPerSecond, Dictionary<string, VmNetworkPlan> Vms);

/// <summary>What the customer chose for one VM.</summary>
/// <param name="MaxMbps">The most it gets, in each direction. Null: as much as the line has.</param>
/// <param name="Share">Its part when the line is full: one with 5 gets five times as much as one with 1.</param>
public sealed record VmNetworkPlan(int? MaxMbps, int Share);
