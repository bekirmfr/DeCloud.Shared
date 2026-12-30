namespace DeCloud.Shared.Contracts;

/// <summary>
/// The private connections ("lines") of one VM: WireGuard inside the VMs, so that only the two
/// VMs at its ends can read what goes over a line. The orchestrator sends this for every VM that
/// has lines with every heartbeat, and the node sees to it that the VM is set up like this.
/// </summary>
/// <param name="Address">
/// The VM's own private address. Null: the VM has no lines any more, take everything away.
/// </param>
/// <param name="Peers">
/// Empty while the orchestrator doesn't know the VM's key yet: the node prepares the VM and
/// reports the key (<see cref="VmLinesReport.PublicKey"/>).
/// </param>
public sealed record VmLines(string? Address, List<VmLinePeer> Peers);

/// <summary>A VM at the other end of a line, as WireGuard calls it.</summary>
/// <param name="Name">What the other VM is called from inside this one. Null if this one doesn't call it.</param>
/// <param name="Calls">What this VM calls there. Written into a file in this VM, for its programs.</param>
/// <param name="Port">
/// The public port that leads to the other VM's WireGuard. Null if this VM doesn't call the other
/// one: then it only waits for its calls.
/// </param>
/// <param name="Host">The public address that goes with it. Null if both VMs are on this node.</param>
/// <param name="Open">The ports of THIS VM that the other one may reach. Every other one is shut.</param>
public sealed record VmLinePeer(string PublicKey, string Address, string? Name, string? Host, int? Port,
    List<VmLineCall> Calls, List<VmLinePort> Open);

/// <param name="Protocol">tcp or udp</param>
/// <param name="Login">Null if the service has no logins for lines.</param>
public sealed record VmLinePort(int Port, string Protocol, VmLineLogin? Login = null);

/// <summary>
/// The other VM's own way into a service here. Both scripts run as root in this VM and get the
/// name in LINE_USER, the first one also LINE_PASSWORD. The two VMs work the password out
/// themselves, from their keys, so nobody else ever has it.
/// </summary>
/// <param name="Create">Makes the login, or sets its password if it is there. Can run again and again.</param>
/// <param name="Remove">Shuts the login. Must not delete what was stored through it.</param>
public sealed record VmLineLogin(string User, string Create, string Remove);

/// <param name="User">See <see cref="VmLineLogin"/>. Null if the service has no logins for lines.</param>
/// <param name="Values">More that a program has to know, such as the name of the database.</param>
public sealed record VmLineCall(int Port, string? User, Dictionary<string, string>? Values);

/// <summary>How the lines of a VM are, reported with every heartbeat.</summary>
/// <param name="PublicKey">
/// Of the key that the VM made for itself. The secret half never leaves the VM. Null together
/// with <see cref="Problem"/>: nothing of any line is left in the VM.
/// </param>
/// <param name="Up">The public keys of the VMs that a line to works right now.</param>
/// <param name="Problem">Why the VM could not be set up, in words for its owner.</param>
public sealed record VmLinesReport(string? PublicKey, List<string> Up, string? Problem);
