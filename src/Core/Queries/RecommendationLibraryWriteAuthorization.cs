using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Administrator-only writes to the recommendation library (spec feature 3).</summary>
public static class RecommendationLibraryWriteAuthorization
{
    private const string AdministratorsOnlyMessage = "Only administrators can create or edit library items.";

    /// <summary>Returns a failure result when the caller may not write; otherwise null.</summary>
    public static RecommendationResult? TryGetDeniedResult(Employee? currentUser) =>
        currentUser is { Profile: UserProfile.Administrator }
            ? null
            : RecommendationResult.Failure(AdministratorsOnlyMessage);
}
