namespace DeCloud.Shared.Models;

/// <summary>
/// Single source of truth for the addresses behind a relay. A relay with subnet S (an even
/// number) has 10.20.S.0/23, which is two blocks of 256 addresses:
/// <code>
/// 10.20.S.1 - .126        a node, n
/// 10.20.S.199, .202       the DHT and block store on the relay's own node
/// 10.20.S.254             the relay
/// 10.20.(S+1).n           the DHT of node n
/// 10.20.(S+1).(n + 128)   the block store of node n
/// </code>
/// So a node's address decides those of its system VMs, and no two can be the same.
/// Subnet 0 is the Orchestrator's own. The relay program (system-vms/relay in
/// DeCloud.Builds) takes no address outside its /23.
/// </summary>
public static class RelaySubnetLayout
{
    /// <summary>The highest last number of a node, and so the most nodes one relay has room for.</summary>
    public const int MaxNodes = 126;

    /// <summary>Last number of the DHT on the relay's own node.</summary>
    public const int DhtRelayNodeOctet = 199;

    /// <summary>Last number of the block store on the relay's own node.</summary>
    public const int BlockStoreRelayNodeOctet = 202;

    /// <summary>Every subnet that a relay can have.</summary>
    public static IEnumerable<int> Subnets => Enumerable.Range(1, 127).Select(n => 2 * n);

    public static bool IsSubnet(int subnet) => subnet is >= 2 and <= 254 && subnet % 2 == 0;

    /// <summary>The addresses of a relay, as WireGuard wants them.</summary>
    public static string Cidr(int subnet) => $"10.20.{subnet}.0/23";

    /// <summary>
    /// The address of the DHT ("dht") or block store ("blockstore") of the node with this
    /// address. Null if that is no address of a node.
    /// </summary>
    public static string? SystemVmIp(string nodeIp, string role)
    {
        var parts = nodeIp.Split('.');
        if (parts.Length != 4 || parts[0] != "10" || parts[1] != "20" ||
            !int.TryParse(parts[2], out var subnet) || !IsSubnet(subnet) ||
            !int.TryParse(parts[3], out var node) || node is < 1 or > MaxNodes)
            return null;

        return role switch
        {
            ObligationRole.Dht => $"10.20.{subnet + 1}.{node}",
            ObligationRole.BlockStore => $"10.20.{subnet + 1}.{node + 128}",
            _ => null,
        };
    }
}
