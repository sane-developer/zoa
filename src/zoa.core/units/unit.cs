namespace zoa.core.units;

/// <summary>
///     One client's project, and the starting point for everything zoa knows about it.
/// </summary>
/// <param name="Identifier">
///     Short name used in commands, e.g. "client-2".
/// </param>
public record Unit(string Identifier)
{
    /// <summary>
    ///     Every machine in the project, whichever stages use it.
    /// </summary>
    public required List<Machine> Machines { get; init; }

    /// <summary>
    ///     The stages the project is deployed to, e.g. dev, test and prod.
    /// </summary>
    public required List<Stage> Stages { get; init; }
}
