using ClearMeasure.Bootcamp.DataAccess;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess;

[TestFixture]
public class SqliteSchemaUpgradeTests
{
    [Test]
    public void ShouldCreateSavedSearchViewTable_WhenMissingFromExistingDatabase_AndBeIdempotent()
    {
        using var connection = OpenMemoryConnection();
        CreateLegacyEmployeeTable(connection);

        Exec(connection, SqliteSchemaUpgrade.CreateSavedSearchViewSql);
        Exec(connection, SqliteSchemaUpgrade.CreateSavedSearchViewSql);

        using var check = connection.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE name IN ('SavedSearchView','IX_SavedSearchView_EmployeeId_Name')";
        Convert.ToInt32(check.ExecuteScalar()).ShouldBe(2);
    }

    [Test]
    public void ShouldCreateTeamAndVendorTables_WhenMissingFromExistingDatabase_AndBeIdempotent()
    {
        using var connection = OpenMemoryConnection();
        CreateLegacyEmployeeTable(connection);
        Exec(connection, SqliteSchemaUpgrade.CreateTeamAndVendorSql);
        Exec(connection, SqliteSchemaUpgrade.CreateTeamAndVendorSql);

        using var check = connection.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE name IN ('Team','Vendor','TeamMember')";
        Convert.ToInt32(check.ExecuteScalar()).ShouldBe(3);
    }

    [Test]
    public void Should_AddEmployeeProfileColumns_WhenMissingFromLegacyEmployeeTable_AndBeIdempotent()
    {
        using var connection = OpenMemoryConnection();
        CreateLegacyEmployeeTable(connection);

        var options = new DbContextOptionsBuilder<EmployeeSchemaProbeContext>()
            .UseSqlite(connection)
            .Options;
        using var context = new EmployeeSchemaProbeContext(options);

        SqliteSchemaUpgrade.EnsureCreatedAndUpgraded(context);
        SqliteSchemaUpgrade.EnsureCreatedAndUpgraded(context);

        AssertEmployeeProfileColumnsExist(connection);
    }

    private static SqliteConnection OpenMemoryConnection()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    private static void CreateLegacyEmployeeTable(SqliteConnection connection) =>
        Exec(connection, """CREATE TABLE "Employee" ("Id" TEXT NOT NULL PRIMARY KEY)""");

    private static void Exec(SqliteConnection connection, string sql)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    private static void AssertEmployeeProfileColumnsExist(SqliteConnection connection)
    {
        foreach (var column in new[] { "Profile", "ManagerId", "Active" })
        {
            using var check = connection.CreateCommand();
            check.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('Employee') WHERE name = '{column}'";
            Convert.ToInt32(check.ExecuteScalar()).ShouldBe(1);
        }
    }

    private sealed class EmployeeSchemaProbeContext(DbContextOptions<EmployeeSchemaProbeContext> options)
        : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            new EmployeeMap().Map(modelBuilder);
    }
}
