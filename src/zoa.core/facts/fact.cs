namespace zoa.core.facts;

/// <summary>
///     One thing that is known, or known to be missing, about a machine or a stage.
/// </summary>
/// <remarks>
///     Create facts through <see cref="FactFactory"/>, which sets the dates and the special values "none" and "unrecorded".
/// </remarks>
/// <param name="Value">
///     What is true, e.g. "SQL Server" or "14:00-06:00".
/// </param>
/// <param name="Source">
///     Who or what the value came from, e.g. "client's admin".
/// </param>
/// <param name="Created">
///     When the fact was first recorded.
/// </param>
/// <param name="Refreshed">
///     When the fact was last confirmed. The older it is, the less it should be trusted.
/// </param>
public record Fact(string Value, string Source, DateTime Created, DateTime Refreshed)
{
    /// <summary>
    ///     Details that have no field of their own, e.g. "queries can take a week to get approved".
    /// </summary>
    public required List<string> Notes { get; init; }
}
