using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Active employees only, for owner pickers (spec feature 1: inactive users cannot be owners).
/// Same ordering and paging as <see cref="EmployeeGetAllQuery"/>.
/// </summary>
public sealed class ActiveEmployeesForOwnerQuery : IRequest<Employee[]>, IRemotableRequest
{
    /// <inheritdoc cref="EmployeeGetAllQuery.MaxTake" />
    public const int MaxTake = EmployeeGetAllQuery.MaxTake;

    /// <summary>Rows to skip. Negative values are treated as zero.</summary>
    public int Skip { get; init; }

    /// <summary>Rows to return, from 1 through <see cref="MaxTake"/>.</summary>
    public int Take { get; init; } = MaxTake;
}
