using ClearMeasure.Bootcamp.Core;

namespace ClearMeasure.Bootcamp.UnitTests.TestSupport;

/// <summary>
/// A file-backed <see cref="IDatabaseConfiguration"/> for unit tests that spin up an isolated
/// SQLite database instead of a shared integration-test host.
/// </summary>
public sealed class FileDbConfig(string connectionString) : IDatabaseConfiguration
{
    /// <inheritdoc />
    public string GetConnectionString() => connectionString;

    /// <inheritdoc />
    public void ResetConnectionPool()
    {
    }
}
