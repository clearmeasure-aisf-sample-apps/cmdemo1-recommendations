using ClearMeasure.Bootcamp.Core.Queries;
using FluentValidation;

namespace ClearMeasure.Bootcamp.Core.Validation;

/// <summary>
/// Validator for <see cref="EmployeeManagerChainQuery"/>.
/// </summary>
public sealed class EmployeeManagerChainQueryValidator : AbstractValidator<EmployeeManagerChainQuery>
{
    /// <summary>Requires a non-empty employee id.</summary>
    public EmployeeManagerChainQueryValidator()
    {
        RuleFor(query => query.EmployeeId).NotEmpty();
    }
}
