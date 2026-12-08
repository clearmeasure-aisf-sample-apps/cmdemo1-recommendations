using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Authorization outcomes for renaming pillar reference list display labels.</summary>
public static class ReferenceListPillarRenameAuthorization
{
    private const string NotPillarMessage = "Only pillar labels can be renamed.";
    private const string NotAdministratorMessage = "Only administrators can rename pillar labels.";

    /// <summary>Returns a failure result when the command or caller is not permitted to rename; otherwise null.</summary>
    public static UpdateReferenceListItemLabelResult? TryGetDeniedResult(
        UpdateReferenceListItemLabelCommand command,
        Employee? currentUser)
    {
        var listDenied = TryGetListDeniedResult(command);
        if (listDenied is not null)
        {
            return listDenied;
        }

        return TryGetUserDeniedResult(currentUser);
    }

    /// <summary>Returns a failure result when the list is not the pillar list; otherwise null.</summary>
    public static UpdateReferenceListItemLabelResult? TryGetListDeniedResult(UpdateReferenceListItemLabelCommand command) =>
        command.TargetsRenamableList()
            ? null
            : new UpdateReferenceListItemLabelResult(false, NotPillarMessage);

    /// <summary>Returns a failure result when the caller is not an administrator; otherwise null.</summary>
    public static UpdateReferenceListItemLabelResult? TryGetUserDeniedResult(Employee? currentUser) =>
        currentUser is { Profile: UserProfile.Administrator }
            ? null
            : new UpdateReferenceListItemLabelResult(false, NotAdministratorMessage);
}
