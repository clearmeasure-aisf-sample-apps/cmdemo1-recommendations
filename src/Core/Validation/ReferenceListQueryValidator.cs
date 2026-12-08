using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using FluentValidation;

namespace ClearMeasure.Bootcamp.Core.Validation;

/// <summary>Shape validation for <see cref="ReferenceListQuery"/>.</summary>
public sealed class ReferenceListQueryValidator : AbstractValidator<ReferenceListQuery>
{
    public ReferenceListQueryValidator()
    {
        RuleFor(query => query.ListKey)
            .MaximumLength(ReferenceListItem.KeyMaxLength)
            .When(query => !string.IsNullOrEmpty(query.ListKey));
    }
}
