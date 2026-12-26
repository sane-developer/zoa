namespace zoa.core.facts;

/// <summary>
///     Creates facts and stamps them with the current time.
/// </summary>
/// <param name="time">
///     Clock to read the current time from.
/// </param>
public sealed class FactFactory(TimeProvider time)
{
    /// <summary>
    ///     Records a value for the first time.
    /// </summary>
    /// <param name="value">
    ///     What is true.
    /// </param>
    /// <param name="source">
    ///     Who or what the value came from.
    /// </param>
    /// <param name="notes">
    ///     Details that have no field of their own.
    /// </param>
    public Fact New(string value, string source, IEnumerable<string> notes)
    {
        var now = time.GetLocalNow().DateTime;

        return new(Value: value, Source: source, Created: now, Refreshed: now)
        {
            Notes = [.. notes]
        };
    }

    /// <summary>
    ///     Records a value that was confirmed or changed, keeping the date the fact was first recorded.
    /// </summary>
    /// <param name="value">
    ///     What is true now.
    /// </param>
    /// <param name="source">
    ///     Who or what confirmed it.
    /// </param>
    /// <param name="notes">
    ///     Details that have no field of their own.
    /// </param>
    /// <param name="created">
    ///     When the fact was first recorded.
    /// </param>
    public Fact Refresh(string value, string source, IEnumerable<string> notes, DateTime created)
    {
        var now = time.GetLocalNow().DateTime;

        return new(Value: value, Source: source, Created: created, Refreshed: now)
        {
            Notes = [.. notes]
        };
    }

    /// <summary>
    ///     Records that something doesn't exist, e.g. the web server of a machine that only runs a database.
    /// </summary>
    /// <param name="source">
    ///     Who or what confirmed it doesn't exist.
    /// </param>
    /// <param name="created">
    ///     When the fact was first recorded.
    /// </param>
    public Fact None(string source, DateTime created)
    {
        var now = time.GetLocalNow().DateTime;

        return new(Value: "none", Source: source, Created: created, Refreshed: now)
        {
            Notes = []
        };
    }

    /// <summary>
    ///     Marks a gap: nobody has written this down yet, so ask instead of guessing.
    /// </summary>
    /// <param name="created">
    ///     When the gap was first recorded.
    /// </param>
    public Fact Unrecorded(DateTime created)
    {
        var now = time.GetLocalNow().DateTime;

        return new(Value: "unrecorded", Source: "none", Created: created, Refreshed: now)
        {
            Notes = []
        };
    }
}
