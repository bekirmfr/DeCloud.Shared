namespace DeCloud.Shared.Models;

/// <summary>What a node's processor delivered in the orchestrator's own test, next to what the node claims.</summary>
public class ProcessorSpeed
{
    /// <summary>The cores that the node said it has when the test began.</summary>
    public int ClaimedCores { get; set; }
    /// <summary>Steps per second of one core with the others idle.</summary>
    public long FastestCore { get; set; }
    /// <summary>Steps per second of all claimed cores together.</summary>
    public long AllCores { get; set; }
    public DateTime MeasuredAt { get; set; }

    /// <summary>All cores together did the work of this many of the fastest one.</summary>
    public double CoresDelivered => FastestCore > 0 ? Math.Round((double)AllCores / FastestCore, 1) : 0;
}
