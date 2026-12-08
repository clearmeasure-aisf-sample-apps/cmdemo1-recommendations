using ClearMeasure.Bootcamp.Core.Queries;
using FluentValidation;

namespace ClearMeasure.Bootcamp.Core.Validation;

/// <summary>
/// Validator for <see cref="ActiveEmployeesForOwnerQuery"/>.
/// </summary>
public sealed class ActiveEmployeesForOwnerQueryValidator : AbstractValidator<ActiveEmployeesForOwnerQuery>
{
    /// <summary>Registers paging rules matching <see cref="EmployeeGetAllQueryValidator"/>.</summary>
    public ActiveEmployeesForOwnerQueryValidator()
    {
        RuleFor(query => query.Skip).GreaterThanOrEqualTo(0);
        RuleFor(query => query.Take).InclusiveBetween(1, ActiveEmployeesForOwnerQuery.MaxTake);
    }
}
