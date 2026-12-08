using ClearMeasure.Bootcamp.DataAccess;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.Data.Sqlite;

namespace ClearMeasure.Bootcamp.UnitTests.TestSupport;

/// <summary>SQLite <see cref="DataContext"/> for handler unit tests.</summary>
public abstract class SqliteDataContextFixture
{
    private string _dbPath = null!;

    protected DataContext Context { get; private set; } = null!;

    [SetUp]
    public void SetUpDataContext()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"{GetType().Name}_{Guid.NewGuid():N}.db");
        Context = new DataContext(new FileDbConfig($"Data Source={_dbPath}"));
        SqliteSchemaUpgrade.EnsureCreatedAndUpgraded(Context);
    }

    [TearDown]
    public async Task TearDownDataContext()
    {
        await Context.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}
