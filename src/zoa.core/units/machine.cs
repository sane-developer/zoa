using zoa.core.facts;

namespace zoa.core.units;

/// <summary>
///     A server the project uses, described part by part.
/// </summary>
/// <remarks>
///     Every part is required. If the machine doesn't have one, fill it with
///     <see cref="FactFactory.None"/>. If nobody knows, use <see cref="FactFactory.Unrecorded"/>.
/// </remarks>
/// <param name="Identifier">
///     Short name used in commands, e.g. "web-dev".
/// </param>
public record Machine(string Identifier)
{
    public required Host Host { get; init; }

    public required System System { get; init; }

    public required WebServer WebServer { get; init; }

    public required Cache Cache { get; init; }

    public required Database Database { get; init; }

    public required Storage Storage { get; init; }

    public required Hardware Hardware { get; init; }

    public required Connection Connection { get; init; }
}

/// <summary>
///     Where the machine runs and who looks after it.
/// </summary>
/// <param name="Provider">
///     Who hosts it, e.g. "Google Cloud".
/// </param>
/// <param name="Model">
///     How it is hosted, e.g. "on-premise".
/// </param>
/// <param name="Administrator">
///     Who runs the machine and grants access to it.
/// </param>
public record Host(Fact Provider, Fact Model, Fact Administrator);

/// <summary>
///     The operating system and what is installed on it.
/// </summary>
/// <remarks>
///     Shares its name with the .NET namespace. Outside this namespace, create it with <c>new(...)</c>,
///     because <c>new System(...)</c> doesn't compile there.
/// </remarks>
/// <param name="Name">
///     Name of the operating system, e.g. "Windows Server".
/// </param>
/// <param name="Version">
///     Version of the operating system, e.g. "2016".
/// </param>
/// <param name="Runtimes">
///     Installed .NET runtimes, which decide what can run there.
/// </param>
/// <param name="TimeZone">
///     Time zone of the machine, which decides when scheduled jobs start.
/// </param>
public record System(Fact Name, Fact Version, Fact Runtimes, Fact TimeZone);

/// <summary>
///     The web server that runs the application.
/// </summary>
/// <param name="Product">
///     Name of the web server, e.g. "IIS".
/// </param>
/// <param name="Version">
///     Version of the web server.
/// </param>
/// <param name="Account">
///     Account the application runs as, which decides its file and database permissions.
/// </param>
/// <param name="RequestTimeout">
///     How long a request can take before it is cut off.
/// </param>
/// <param name="UploadLimit">
///     Largest request the server accepts.
/// </param>
public record WebServer(Fact Product, Fact Version, Fact Account, Fact RequestTimeout, Fact UploadLimit);

/// <summary>
///     The cache the application uses.
/// </summary>
/// <param name="Product">
///     Name of the cache, e.g. "Redis".
/// </param>
/// <param name="IsShared">
///     Whether several machines use the same cache.
/// </param>
/// <param name="IsPersistent">
///     Whether cached data survives a restart.
/// </param>
public record Cache(Fact Product, Fact IsShared, Fact IsPersistent);

/// <summary>
///     The database server running on the machine.
/// </summary>
/// <param name="Product">
///     Name of the database server, e.g. "SQL Server".
/// </param>
/// <param name="Version">
///     Version of the database server, e.g. "2016".
/// </param>
/// <param name="CompatibilityLevel">
///     Version the database behaves as, which can be older than the server and limits the SQL that works.
/// </param>
/// <param name="Collation">
///     Rules for sorting and comparing text, including case sensitivity.
/// </param>
/// <param name="Size">
///     How much data it holds.
/// </param>
/// <param name="QueryAccess">
///     Who can run queries, and how.
/// </param>
/// <param name="Migrations">
///     How schema changes are applied, e.g. "manual".
/// </param>
public record Database(Fact Product, Fact Version, Fact CompatibilityLevel, Fact Collation, Fact Size, Fact QueryAccess, Fact Migrations);

/// <summary>
///     Where the application keeps its files.
/// </summary>
/// <param name="Kind">
///     Type of storage, e.g. "HDD", "network share" or "blob".
/// </param>
/// <param name="Capacity">
///     How much it can hold, e.g. "1 TB".
/// </param>
/// <param name="Billing">
///     What using it costs, e.g. a price per write.
/// </param>
public record Storage(Fact Kind, Fact Capacity, Fact Billing);

/// <summary>
///     The resources the machine has.
/// </summary>
/// <param name="RAM">
///     Amount of memory, e.g. "12 GB".
/// </param>
/// <param name="CPU">
///     Processor model and number of cores.
/// </param>
public record Hardware(Fact RAM, Fact CPU);

/// <summary>
///     How to get into the machine, and what the machine can reach.
/// </summary>
/// <param name="RDP">
///     Whether Remote Desktop is available.
/// </param>
/// <param name="SSH">
///     Whether SSH is available.
/// </param>
/// <param name="FTP">
///     Whether FTP is available.
/// </param>
/// <param name="VPN">
///     Whether a VPN is needed, and which one.
/// </param>
/// <param name="Outbound">
///     What the machine can reach outside its network, e.g. external APIs.
/// </param>
public record Connection(Fact RDP, Fact SSH, Fact FTP, Fact VPN, Fact Outbound);
