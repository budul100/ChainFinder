namespace ChainFinder.Settings;

/// <summary>
/// Specifies how chains are reduced after they are found.
/// </summary>
public enum ReductionType
{
    /// <summary>
    /// Keeps raw maximal chains without dropping or cutting them.
    /// </summary>
    None,

    /// <summary>
    /// Drops chains that are a contiguous part of a longer chain.
    /// </summary>
    Overlaps,

    /// <summary>
    /// Cuts chains at edges already used by a longer chain.
    /// </summary>
    NonOverlaps
}
