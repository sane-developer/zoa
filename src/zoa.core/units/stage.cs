using zoa.core.facts;

namespace zoa.core.units;

/// <summary>
///     A place the project is deployed to, such as dev, test or prod, and how deployments to it work.
/// </summary>
/// <param name="Identifier">
///     Short name used in commands, e.g. "prod".
/// </param>
/// <param name="DeploymentWindow">
///     When deploying is allowed, e.g. "14:00-06:00" or "anytime".
/// </param>
/// <param name="DeploymentScope">
///     What a deployment contains, e.g. "code only".
/// </param>
/// <param name="DeploymentOwner">
///     Who runs the deployments.
/// </param>
/// <param name="DataKind">
///     Whether the stage holds real or test data.
/// </param>
public record Stage(string Identifier, Fact DeploymentWindow, Fact DeploymentScope, Fact DeploymentOwner, Fact DataKind)
{
    /// <summary>
    ///     The <see cref="Machine.Identifier"/> of each machine the stage uses. Stages can share a machine.
    /// </summary>
    public required List<string> Machines { get; init; }
}
