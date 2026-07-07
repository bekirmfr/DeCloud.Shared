namespace DeCloud.Shared.Enums
{
    /// <summary>
    /// Quality tier for VM scheduling — used in both orchestrator decisions
    /// and node agent CPU quota calculations.
    ///
    /// WARNING: the numeric values run INVERSE to quality — Guaranteed (best)
    /// is 0, Burstable (worst) is 3. Never compare tiers with a raw &lt;/&gt;
    /// on the enum value; use <see cref="QualityTierComparison"/>, which names
    /// the inversion in one place.
    /// </summary>
    public enum QualityTier
    {
        /// <summary>Dedicated resources, 1:1 CPU. Requires 4000+ benchmark.</summary>
        Guaranteed = 0,
        /// <summary>High performance, 1.6:1 CPU. Requires 2500+ benchmark.</summary>
        Standard = 1,
        /// <summary>Balanced, 2.7:1 CPU. Requires 1500+ benchmark.</summary>
        Balanced = 2,
        /// <summary>Best-effort, 4:1 CPU. Minimum 1000 benchmark.</summary>
        Burstable = 3
    }

    /// <summary>
    /// Tier ordering helpers. The <see cref="QualityTier"/> enum values are
    /// inverse to quality (Guaranteed=0 best, Burstable=3 worst); this type
    /// is the single place that fact is encoded, so callers read by intent
    /// ("meets floor") instead of a &lt;/&gt; that looks backwards.
    /// </summary>
    public static class QualityTierComparison
    {
        /// <summary>
        /// True when <paramref name="tier"/> is at least as good as
        /// <paramref name="floor"/> — i.e. the same tier or a higher-quality
        /// one. Because higher quality is a LOWER enum value, "at least as
        /// good" is a numeric &lt;=.
        /// </summary>
        public static bool MeetsFloor(QualityTier tier, QualityTier floor)
            => (int)tier <= (int)floor;
    }
}