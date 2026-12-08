using ClearMeasure.Bootcamp.DataAccess;
using Microsoft.Data.Sqlite;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class SqliteSchemaUpgradeTests
{
    [Test]
    public void Should_NoOp_WhenEmployeeTableIsMissing()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        SqliteSchemaUpgrade.EnsureEmployeeProfileColumns(connection);
    }

    [Test]
    public void Should_AddEmployeeProfileColumns_WhenLegacyEmployeeTableExists()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        Exec(connection, """CREATE TABLE "Employee" ("Id" TEXT NOT NULL PRIMARY KEY)""");

        SqliteSchemaUpgrade.EnsureEmployeeProfileColumns(connection);
        SqliteSchemaUpgrade.EnsureEmployeeProfileColumns(connection);

        CountProfileColumns(connection).ShouldBe(3);
    }

    [Test]
    public void Should_SkipExistingProfileColumns_WhenAlreadyPresent()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        Exec(connection, """
            CREATE TABLE "Employee" (
                "Id" TEXT NOT NULL PRIMARY KEY,
                "Profile" INTEGER NOT NULL DEFAULT 1,
                "ManagerId" TEXT NULL,
                "Active" INTEGER NOT NULL DEFAULT 1
            )
            """);

        SqliteSchemaUpgrade.EnsureEmployeeProfileColumns(connection);

        CountProfileColumns(connection).ShouldBe(3);
    }

    private static int CountProfileColumns(SqliteConnection connection)
    {
        using var check = connection.CreateCommand();
        check.CommandText = """
            SELECT COUNT(*) FROM pragma_table_info('Employee')
            WHERE name IN ('Profile', 'ManagerId', 'Active')
            """;
        return Convert.ToInt32(check.ExecuteScalar());
    }

    private static void Exec(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
