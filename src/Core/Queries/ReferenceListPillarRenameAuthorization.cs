using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Authorization outcomes for renaming pillar reference list display labels.</summary>
public static class ReferenceListPillarRenameAuthorization
{
    /// <summary>Returns a failure result when the command or caller is not permitted to rename; otherwise null.</summary>
    public static UpdateReferenceListItemLabelResult? TryGetDeniedResult(
        UpdateReferenceListItemLabelCommand command,
        Employee? currentUser)
    {
        if (!command.TargetsRenamableList())
        {
            return new UpdateReferenceListItemLabelResult(false, "Only pillar labels can be renamed.");
        }

        if (currentUser is not { Profile: UserProfile.Administrator })
        {
            return new UpdateReferenceListItemLabelResult(false, "Only administrators can rename pillar labels.");
        }

        return null;
    }
}
