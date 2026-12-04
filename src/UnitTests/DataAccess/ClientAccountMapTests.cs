using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class ClientAccountMapTests
{
    private sealed class TestContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new ClientAccountMap().Map(modelBuilder);
        }
    }

    private static IModel BuildModel()
    {
        var options = new DbContextOptionsBuilder<TestContext>().UseSqlite("DataSource=:memory:").Options;
        using var context = new TestContext(options);
        return context.Model;
    }

    [Test]
    public void Map_Should_TargetClientAccountTableInDbo()
    {
        var entityType = BuildModel().FindEntityType(typeof(ClientAccount))!;

        entityType.GetTableName().ShouldBe("ClientAccount");
        entityType.GetSchema().ShouldBe("dbo");
    }

    [Test]
    public void Map_Should_ApplyMaxLengthsFromConstants()
    {
        var entityType = BuildModel().FindEntityType(typeof(ClientAccount))!;

        entityType.FindProperty(nameof(ClientAccount.Name))!.GetMaxLength().ShouldBe(ClientAccount.NameMaxLength);
        entityType.FindProperty(nameof(ClientAccount.EmailAddress))!.GetMaxLength()
            .ShouldBe(ClientAccount.EmailAddressMaxLength);
    }
}
