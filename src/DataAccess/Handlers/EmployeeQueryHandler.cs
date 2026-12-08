using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

public class EmployeeQueryHandler(DataContext context)
    : IRequestHandler<EmployeeByUserNameQuery, Employee>,
        IRequestHandler<EmployeeGetAllQuery, Employee[]>,
        IRequestHandler<ActiveEmployeesForOwnerQuery, Employee[]>,
        IRequestHandler<EmployeeManagerChainQuery, Employee[]>
{
    public async Task<Employee> Handle(EmployeeByUserNameQuery request,
        CancellationToken cancellationToken = default)
    {
        var employee = await context.Set<Employee>()
            .Include("Roles")
            .SingleAsync(emp => emp.UserName == request.Username, cancellationToken);
        return employee;
    }

    public Task<Employee[]> Handle(EmployeeGetAllQuery request, CancellationToken cancellationToken = default) =>
        QueryPagedEmployees(request.Skip, request.Take, activeOnly: false, cancellationToken);

    public Task<Employee[]> Handle(ActiveEmployeesForOwnerQuery request, CancellationToken cancellationToken = default) =>
        QueryPagedEmployees(request.Skip, request.Take, activeOnly: true, cancellationToken);

    public async Task<Employee[]> Handle(EmployeeManagerChainQuery request, CancellationToken cancellationToken = default)
    {
        var employee = await context.Set<Employee>()
            .AsNoTracking()
            .SingleAsync(row => row.Id == request.EmployeeId, cancellationToken);
        var managerLinks = await context.Set<Employee>()
            .AsNoTracking()
            .Select(row => new { row.Id, row.ManagerId })
            .ToListAsync(cancellationToken);
        var managerIdByEmployee = managerLinks.ToDictionary(row => row.Id, row => row.ManagerId);
        var chainIds = EmployeeHierarchy.WalkManagerIds(employee.Id, employee.ManagerId, managerIdByEmployee);
        if (chainIds.Count == 0)
        {
            return [];
        }

        var managers = await context.Set<Employee>()
            .AsNoTracking()
            .Where(row => chainIds.Contains(row.Id))
            .ToListAsync(cancellationToken);
        var managerById = managers.ToDictionary(row => row.Id);
        return chainIds.Where(managerById.ContainsKey).Select(id => managerById[id]).ToArray();
    }

    private async Task<Employee[]> QueryPagedEmployees(
        int skip,
        int take,
        bool activeOnly,
        CancellationToken cancellationToken)
    {
        var pageTake = Math.Clamp(take, 1, EmployeeGetAllQuery.MaxTake);
        var pageSkip = Math.Max(skip, 0);
        var ids = await QueryEmployeePageIds(pageSkip, pageTake, activeOnly, cancellationToken);
        if (ids.Count == 0)
        {
            return [];
        }

        return await LoadEmployeesByIds(ids, cancellationToken);
    }

    private async Task<List<Guid>> QueryEmployeePageIds(
        int skip,
        int take,
        bool activeOnly,
        CancellationToken cancellationToken)
    {
        // Page the keys first. Including Roles in the same statement would make Skip/Take
        // apply to the join rows instead of employees.
        var baseQuery = context.Set<Employee>().AsNoTracking();
        if (activeOnly)
        {
            baseQuery = baseQuery.Where(employee => employee.Active);
        }

        return await baseQuery
            .OrderBy(employee => employee.LastName)
            .ThenBy(employee => employee.FirstName)
            .ThenBy(employee => employee.UserName)
            .Skip(skip)
            .Take(take)
            .Select(employee => employee.Id)
            .ToListAsync(cancellationToken);
    }

    private async Task<Employee[]> LoadEmployeesByIds(List<Guid> ids, CancellationToken cancellationToken)
    {
        var employees = await context.Set<Employee>()
            .AsNoTracking()
            .Include(employee => employee.Roles)
            .Where(employee => ids.Contains(employee.Id))
            .ToListAsync(cancellationToken);

        return OrderByName(employees);
    }

    private static Employee[] OrderByName(IEnumerable<Employee> employees) =>
        employees
            .OrderBy(employee => employee.LastName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(employee => employee.FirstName, StringComparer.OrdinalIgnoreCase)
            .ToArray();
}
