using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class ClientAccountTests
{
    [Test]
    public void NameMaxLength_Should_Be100()
    {
        ClientAccount.NameMaxLength.ShouldBe(100);
    }

    [Test]
    public void EmailAddressMaxLength_Should_Be255()
    {
        ClientAccount.EmailAddressMaxLength.ShouldBe(255);
    }

    [Test]
    public void NewClientAccount_Should_HoldNameEmailAddressAndCreatedDate()
    {
        var name = "Acme";
        var email = "pat@acme.test";
        var created = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

        var account = new ClientAccount { Name = name, EmailAddress = email, CreatedDate = created };

        account.Name.ShouldBe(name);
        account.EmailAddress.ShouldBe(email);
        account.CreatedDate.ShouldBe(created);
    }
}
