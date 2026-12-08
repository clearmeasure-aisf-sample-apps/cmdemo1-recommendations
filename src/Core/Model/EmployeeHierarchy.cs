namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// Role hierarchy helpers for <see cref="Employee"/> manager links.
/// </summary>
public static class EmployeeHierarchy
{
    /// <summary>
    /// Walks from the employee's manager upward until there is no manager or a cycle is detected.
    /// </summary>
    public static IReadOnlyList<Employee> WalkManagers(
        Employee employee,
        Func<Guid, Employee?> resolveById)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(resolveById);

        var chain = new List<Employee>();
        var visited = new HashSet<Guid> { employee.Id };
        var nextId = employee.ManagerId;
        while (nextId is Guid managerId)
        {
            if (!visited.Add(managerId))
            {
                break;
            }

            var manager = resolveById(managerId);
            if (manager is null)
            {
                break;
            }

            chain.Add(manager);
            nextId = manager.ManagerId;
        }

        return chain;
    }
}
