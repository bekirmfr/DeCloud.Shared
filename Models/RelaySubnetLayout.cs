namespace DeCloud.Shared.Models;

/// <summary>
/// Single source of truth for how addresses are laid out within a relay's /24
/// mesh subnet (10.20.{S}.0/24): host tunnel IPs and system-VM mesh IPs.
///
/// Before this class the octet conventions were hand-copied into three places
/// (ObligationStateController, NodeRelayConfigProvider, and the orchestrator's
/// AllocateTunnelIpAsync reservation comments) with no shared definition, so an
/// edit to one could silently desync the mesh. Every copy now aliases these.
///
/// STEP 1 (this change) is a behaviour-preserving consolidation: the values
/// below are exactly today's. The move to a single pooled allocator with a
/// top-of-range system-VM reservation (dynamic pool 10.20.{S}.2-.249,
/// relay-host system VMs .250-.254 with the relay gateway at .254) is a separate
/// change (step 2) that rewrites this class and AllocateTunnelIpAsync together.
/// </summary>
public static class RelaySubnetLayout
{
    /// <summary>
    /// CGNAT system-VM offset: a CGNAT node's DHT VM octet = this + host tunnel
    /// octet (e.g. host .2 -> DHT .232). Removed in step 2 in favour of pooled
    /// allocation; kept now only to single-source the current behaviour.
    /// </summary>
    public const int DhtCgnatOffset = 230;

    /// <summary>
    /// CGNAT system-VM offset: a CGNAT node's BlockStore VM octet = this + host
    /// tunnel octet (e.g. host .2 -> BlockStore .212). Removed in step 2.
    /// </summary>
    public const int BlockStoreCgnatOffset = 210;

    /// <summary>Fixed octet for a relay-host's co-located DHT VM (10.20.{S}.199 today).</summary>
    public const int DhtRelayNodeOctet = 199;

    /// <summary>Fixed octet for a relay-host's co-located BlockStore VM (10.20.{S}.202 today).</summary>
    public const int BlockStoreRelayNodeOctet = 202;
}