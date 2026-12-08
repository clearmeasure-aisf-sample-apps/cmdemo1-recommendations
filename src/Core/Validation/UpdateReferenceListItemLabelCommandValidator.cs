using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using FluentValidation;

namespace ClearMeasure.Bootcamp.Core.Validation;

/// <summary>Shape validation for <see cref="UpdateReferenceListItemLabelCommand"/>.</summary>
public sealed class UpdateReferenceListItemLabelCommandValidator : AbstractValidator<UpdateReferenceListItemLabelCommand>
{
    public UpdateReferenceListItemLabelCommandValidator()
    {
        RuleFor(command => command.ListKey).NotEmpty().MaximumLength(ReferenceListItem.KeyMaxLength);
        RuleFor(command => command.ItemKey).NotEmpty().MaximumLength(ReferenceListItem.KeyMaxLength);
        RuleFor(command => command.DisplayLabel)
            .NotEmpty()
            .MaximumLength(ReferenceListItem.DisplayLabelMaxLength);
    }
}
