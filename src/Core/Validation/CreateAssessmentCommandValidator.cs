using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using FluentValidation;

namespace ClearMeasure.Bootcamp.Core.Validation;

/// <summary>
/// FluentValidation for <see cref="CreateAssessmentCommand"/>: the title is required and every string
/// fits its column. HTTP uses this via <c>HttpEnvelopeValidatorSet</c>. In-process handlers inject this
/// concrete type (not <c>IValidator&lt;T&gt;</c>) and map failures to Failed results.
/// </summary>
public sealed class CreateAssessmentCommandValidator : AbstractValidator<CreateAssessmentCommand>
{
    /// <summary>Defines the rules.</summary>
    public CreateAssessmentCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(Assessment.TitleMaxLength);
        RuleFor(x => x.Description).MaximumLength(Assessment.DescriptionMaxLength);
    }
}
