namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// Role hierarchy helpers for <see cref="Employee"/> manager links.
/// </summary>
public static class EmployeeHierarchy
{
    /// <summary>
    /// Walks manager ids from the employee's manager upward until there is no manager or a cycle is detected.
    /// </summary>
    public static IReadOnlyList<Guid> WalkManagerIds(
        Guid employeeId,
        Guid? firstManagerId,
        IReadOnlyDictionary<Guid, Guid?> managerIdByEmployee)
    {
        ArgumentNullException.ThrowIfNull(managerIdByEmployee);

        var chain = new List<Guid>();
        var visited = new HashSet<Guid> { employeeId };
        var nextId = firstManagerId;
        while (nextId is not null)
        {
            var managerId = nextId.Value;
            if (!visited.Add(managerId))
            {
                break;
            }

            chain.Add(managerId);
            managerIdByEmployee.TryGetValue(managerId, out nextId);
        }

        return chain;
    }
}
