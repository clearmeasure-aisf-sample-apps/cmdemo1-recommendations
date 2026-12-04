using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Validation;
using FluentValidation.TestHelper;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Validation;

[TestFixture]
public class CreateAssessmentCommandValidatorTests
{
    private CreateAssessmentCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateAssessmentCommandValidator();
    }

    [Test]
    public void ShouldFail_WhenTitleIsEmpty()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "", null);

        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Test]
    public void ShouldFail_WhenTitleExceedsMaxLength()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), new string('t', Assessment.TitleMaxLength + 1), null);

        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Test]
    public void ShouldFail_WhenDescriptionExceedsMaxLength()
    {
        var command = new CreateAssessmentCommand(
            Guid.NewGuid(), "Title", new string('d', Assessment.DescriptionMaxLength + 1));

        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Test]
    public void ShouldPass_WhenCommandIsValid()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "Onboarding review", "Details");

        _validator.TestValidate(command).IsValid.ShouldBeTrue();
    }
}
