using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Managers above the given employee, nearest first (spec feature 1).
/// </summary>
public sealed record EmployeeManagerChainQuery(Guid EmployeeId) : IRequest<Employee[]>, IRemotableRequest;
