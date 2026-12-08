using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class ClientAccountMapTests
{
    [Test]
    public void Map_Should_TargetClientAccountTableInDbo()
    {
        var entityType = MapModelBuilder.Build(new ClientAccountMap()).FindEntityType(typeof(ClientAccount))!;

        entityType.GetTableName().ShouldBe("ClientAccount");
        entityType.GetSchema().ShouldBe("dbo");
    }

    [Test]
    public void Map_Should_ApplyMaxLengthsFromConstants()
    {
        var entityType = MapModelBuilder.Build(new ClientAccountMap()).FindEntityType(typeof(ClientAccount))!;

        entityType.FindProperty(nameof(ClientAccount.Name))!.GetMaxLength().ShouldBe(ClientAccount.NameMaxLength);
        entityType.FindProperty(nameof(ClientAccount.EmailAddress))!.GetMaxLength()
            .ShouldBe(ClientAccount.EmailAddressMaxLength);
        entityType.FindProperty(nameof(ClientAccount.AccountStageItemKey))!.GetMaxLength()
            .ShouldBe(ReferenceListItem.KeyMaxLength);
    }
}
