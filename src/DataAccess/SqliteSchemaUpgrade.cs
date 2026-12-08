using System.Data;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess;

/// <summary>
/// SQLite's EnsureCreated is a no-op when the database file already has any tables, so tables added after a
/// file was first created are never created. This applies idempotent creation of such tables (SQLite only;
/// SQL Server schema is managed by the DbUp scripts).
/// </summary>
public static class SqliteSchemaUpgrade
{
    public const string CreateSavedSearchViewSql = """
        CREATE TABLE IF NOT EXISTS "SavedSearchView" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_SavedSearchView" PRIMARY KEY,
            "EmployeeId" TEXT NOT NULL,
            "Name" TEXT NOT NULL,
            "Query" TEXT NOT NULL,
            "CreatedDate" TEXT NOT NULL,
            CONSTRAINT "FK_SavedSearchView_Employee_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employee" ("Id") ON DELETE CASCADE
        );
        CREATE UNIQUE INDEX IF NOT EXISTS "IX_SavedSearchView_EmployeeId_Name" ON "SavedSearchView" ("EmployeeId", "Name");
        """;

    public const string CreateTeamAndVendorSql = """
        CREATE TABLE IF NOT EXISTS "Team" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_Team" PRIMARY KEY,
            "Name" TEXT NOT NULL,
            "Description" TEXT NULL
        );
        CREATE UNIQUE INDEX IF NOT EXISTS "UX_Team_Name" ON "Team" ("Name");
        CREATE TABLE IF NOT EXISTS "Vendor" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_Vendor" PRIMARY KEY,
            "Name" TEXT NOT NULL,
            "Trade" TEXT NULL,
            "ContactName" TEXT NULL,
            "EmailAddress" TEXT NULL,
            "PhoneNumber" TEXT NULL,
            "IsActive" INTEGER NOT NULL DEFAULT 1
        );
        CREATE UNIQUE INDEX IF NOT EXISTS "UX_Vendor_Name" ON "Vendor" ("Name");
        CREATE TABLE IF NOT EXISTS "TeamMember" (
            "TeamId" TEXT NOT NULL,
            "EmployeeId" TEXT NOT NULL,
            CONSTRAINT "PK_TeamMember" PRIMARY KEY ("TeamId", "EmployeeId"),
            CONSTRAINT "FK_TeamMember_Team_TeamId" FOREIGN KEY ("TeamId") REFERENCES "Team" ("Id") ON DELETE CASCADE,
            CONSTRAINT "FK_TeamMember_Employee_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employee" ("Id") ON DELETE RESTRICT
        );
        CREATE INDEX IF NOT EXISTS "IX_TeamMember_EmployeeId" ON "TeamMember" ("EmployeeId");
        """;

    private const string CreateRecommendationSql = """
        CREATE TABLE IF NOT EXISTS "Recommendation" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_Recommendation" PRIMARY KEY,
            "LibraryId" TEXT NOT NULL,
            "Pillar" TEXT NOT NULL,
            "Title" TEXT NOT NULL,
            "Body" TEXT NULL,
            "DefaultPriority" TEXT NULL,
            "Active" INTEGER NOT NULL DEFAULT 1,
            "RecordOwnerId" TEXT NOT NULL
        );
        CREATE INDEX IF NOT EXISTS "IX_Recommendation_Pillar" ON "Recommendation" ("Pillar");
        CREATE UNIQUE INDEX IF NOT EXISTS "UX_Recommendation_LibraryId" ON "Recommendation" ("LibraryId");
        """;

    private const string CreateReferenceListItemSql = """
        CREATE TABLE IF NOT EXISTS "ReferenceListItem" (
            "ListKey" TEXT NOT NULL,
            "ItemKey" TEXT NOT NULL,
            "DisplayLabel" TEXT NOT NULL,
            "SortOrder" INTEGER NOT NULL,
            "Semantics" INTEGER NOT NULL DEFAULT 0,
            CONSTRAINT "PK_ReferenceListItem" PRIMARY KEY ("ListKey", "ItemKey")
        );
        """;

    private const string CreateOpportunitySql = """
        CREATE TABLE IF NOT EXISTS "Opportunity" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_Opportunity" PRIMARY KEY,
            "Name" TEXT NOT NULL,
            "ClientAccountId" TEXT NOT NULL,
            "StageItemKey" TEXT NOT NULL,
            "ClosingDate" TEXT NOT NULL,
            "Amount" TEXT NULL,
            "OwnerId" TEXT NOT NULL,
            "AssignedCmProjectOwnerId" TEXT NULL,
            "Description" TEXT NULL,
            "CreatedDate" TEXT NOT NULL,
            CONSTRAINT "FK_Opportunity_ClientAccount_ClientAccountId" FOREIGN KEY ("ClientAccountId") REFERENCES "ClientAccount" ("Id") ON DELETE CASCADE,
            CONSTRAINT "FK_Opportunity_Employee_OwnerId" FOREIGN KEY ("OwnerId") REFERENCES "Employee" ("Id") ON DELETE RESTRICT
        );
        CREATE INDEX IF NOT EXISTS "IX_Opportunity_ClientAccountId" ON "Opportunity" ("ClientAccountId");
        """;

    /// <summary>EnsureCreated, then idempotently add tables that may be missing from a pre-existing SQLite file.</summary>
    public static void EnsureCreatedAndUpgraded(DbContext context)
    {
        context.Database.EnsureCreated();
        if (context.Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) != true)
        {
            return;
        }

        var connection = OpenSqliteConnection(context);
        EnsureEmployeeProfileColumns(connection);
        EnsureRecommendationLibraryColumns(connection);
        EnsureClientAccountColumns(connection);
        context.Database.ExecuteSqlRaw(CreateSavedSearchViewSql);
        context.Database.ExecuteSqlRaw(CreateTeamAndVendorSql);
        context.Database.ExecuteSqlRaw(CreateRecommendationSql);
        context.Database.ExecuteSqlRaw(CreateReferenceListItemSql);
        context.Database.ExecuteSqlRaw(CreateOpportunitySql);
        ReferenceListSeed.EnsureSeeded(context);
    }

    internal static void EnsureEmployeeProfileColumns(System.Data.Common.DbConnection connection)
    {
        if (!SqliteTableExists(connection, "Employee"))
        {
            return;
        }

        TryAddEmployeeColumn(connection, "Profile", """ALTER TABLE "Employee" ADD COLUMN "Profile" INTEGER NOT NULL DEFAULT 1""");
        TryAddEmployeeColumn(connection, "ManagerId", """ALTER TABLE "Employee" ADD COLUMN "ManagerId" TEXT NULL""");
        TryAddEmployeeColumn(connection, "Active", """ALTER TABLE "Employee" ADD COLUMN "Active" INTEGER NOT NULL DEFAULT 1""");
    }

    private static void EnsureClientAccountColumns(System.Data.Common.DbConnection connection)
    {
        if (!SqliteTableExists(connection, "ClientAccount"))
        {
            return;
        }

        TryAddClientAccountColumn(
            connection,
            "AccountStageItemKey",
            """ALTER TABLE "ClientAccount" ADD COLUMN "AccountStageItemKey" TEXT NOT NULL DEFAULT 'A40'""");
        TryAddClientAccountColumn(
            connection,
            "ClientSuccessManagerId",
            """ALTER TABLE "ClientAccount" ADD COLUMN "ClientSuccessManagerId" TEXT NULL""");
    }

    private static void TryAddClientAccountColumn(
        System.Data.Common.DbConnection connection,
        string column,
        string addColumnSql)
    {
        if (SqliteColumnExists(connection, "ClientAccount", column))
        {
            return;
        }

        using var addColumn = connection.CreateCommand();
        addColumn.CommandText = addColumnSql;
        addColumn.ExecuteNonQuery();
    }

    private static void EnsureRecommendationLibraryColumns(System.Data.Common.DbConnection connection)
    {
        if (!SqliteTableExists(connection, "Recommendation"))
        {
            return;
        }

        TryAddRecommendationColumn(connection, "LibraryId", """ALTER TABLE "Recommendation" ADD COLUMN "LibraryId" TEXT NULL""");
        TryAddRecommendationColumn(connection, "DefaultPriority", """ALTER TABLE "Recommendation" ADD COLUMN "DefaultPriority" TEXT NULL""");
        TryAddRecommendationColumn(connection, "Active", """ALTER TABLE "Recommendation" ADD COLUMN "Active" INTEGER NOT NULL DEFAULT 1""");
        TryAddRecommendationColumn(connection, "RecordOwnerId", """ALTER TABLE "Recommendation" ADD COLUMN "RecordOwnerId" TEXT NULL""");
        BackfillRecommendationLibraryIds(connection);
    }

    private static void BackfillRecommendationLibraryIds(System.Data.Common.DbConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE "Recommendation"
            SET "LibraryId" = 'LEG-' || substr(hex("Id"), 1, 8)
            WHERE "LibraryId" IS NULL OR trim("LibraryId") = '';
            UPDATE "Recommendation"
            SET "RecordOwnerId" = (SELECT "Id" FROM "Employee" ORDER BY "UserName" LIMIT 1)
            WHERE "RecordOwnerId" IS NULL OR trim("RecordOwnerId") = '';
            """;
        command.ExecuteNonQuery();
    }

    private static void TryAddRecommendationColumn(
        System.Data.Common.DbConnection connection,
        string column,
        string addColumnSql)
    {
        if (SqliteColumnExists(connection, "Recommendation", column))
        {
            return;
        }

        using var addColumn = connection.CreateCommand();
        addColumn.CommandText = addColumnSql;
        addColumn.ExecuteNonQuery();
    }

    private static void TryAddEmployeeColumn(
        System.Data.Common.DbConnection connection,
        string column,
        string addColumnSql)
    {
        if (SqliteColumnExists(connection, "Employee", column))
        {
            return;
        }

        using var addColumn = connection.CreateCommand();
        addColumn.CommandText = addColumnSql;
        addColumn.ExecuteNonQuery();
    }

    private static System.Data.Common.DbConnection OpenSqliteConnection(DbContext context)
    {
        var connection = context.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
        }

        return connection;
    }

    private static bool SqliteTableExists(System.Data.Common.DbConnection connection, string table)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @table";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "@table";
        parameter.Value = table;
        command.Parameters.Add(parameter);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static bool SqliteColumnExists(System.Data.Common.DbConnection connection, string table, string column)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('{table}') WHERE name = @column";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "@column";
        parameter.Value = column;
        command.Parameters.Add(parameter);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
}
