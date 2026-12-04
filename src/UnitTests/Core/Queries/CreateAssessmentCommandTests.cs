using System.Reflection;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class CreateAssessmentCommandTests
{
    [Test]
    public void Command_Should_CarryClientId()
    {
        var clientId = Guid.NewGuid();

        var command = new CreateAssessmentCommand(clientId, "Title", null);

        command.ClientId.ShouldBe(clientId);
    }

    [Test]
    public void Command_Should_CarryTitle()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "Onboarding review", null);

        command.Title.ShouldBe("Onboarding review");
    }

    [Test]
    public void Command_Should_CarryDescription()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "Title", "Details");

        command.Description.ShouldBe("Details");
    }

    [Test]
    public void Command_Should_CarryStatus()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "Title", null, AssessmentStatus.Active);

        command.Status.ShouldBe(AssessmentStatus.Active);
    }

    [Test]
    public void DefaultStatus_Should_BeDraft()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "Title", null);

        command.Status.ShouldBe(AssessmentStatus.Draft);
    }

    [Test]
    public void Command_Should_RequireAssessmentsFeatureFlag()
    {
        var attribute = typeof(CreateAssessmentCommand).GetCustomAttribute<RequiresFeatureAttribute>();

        attribute.ShouldNotBeNull();
        attribute!.FeatureName.ShouldBe(FeatureFlagNames.Assessments);
    }
}
