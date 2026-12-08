using ClearMeasure.Bootcamp.DataAccess;
using Microsoft.Data.Sqlite;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class SqliteSchemaUpgradeTests
{
    [Test]
    public void Should_AddEmployeeProfileColumns_WhenLegacyEmployeeTableExists()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using (var create = connection.CreateCommand())
        {
            create.CommandText = """CREATE TABLE "Employee" ("Id" TEXT NOT NULL PRIMARY KEY)""";
            create.ExecuteNonQuery();
        }

        SqliteSchemaUpgrade.EnsureEmployeeProfileColumns(connection);
        SqliteSchemaUpgrade.EnsureEmployeeProfileColumns(connection);

        using var check = connection.CreateCommand();
        check.CommandText = """
            SELECT COUNT(*) FROM pragma_table_info('Employee')
            WHERE name IN ('Profile', 'ManagerId', 'Active')
            """;
        Convert.ToInt32(check.ExecuteScalar()).ShouldBe(3);
    }
}
