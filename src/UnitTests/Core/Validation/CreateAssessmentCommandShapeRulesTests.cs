using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Validation;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Validation;

[TestFixture]
public class CreateAssessmentCommandShapeRulesTests
{
    [Test]
    public void ErrorMessages_ShouldContainValidationMessage_WhenTitleIsEmpty()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "", null);

        new CreateAssessmentCommandShapeRules(new CreateAssessmentCommandValidator()).ErrorMessages(command)
            .ShouldContain("'Title' must not be empty.");
    }

    [Test]
    public void ErrorMessages_Should_BeEmpty_WhenTitleIsValid()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "Onboarding review", null);

        new CreateAssessmentCommandShapeRules(new CreateAssessmentCommandValidator()).ErrorMessages(command)
            .ShouldBeEmpty();
    }
}
