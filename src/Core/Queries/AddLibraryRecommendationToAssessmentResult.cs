namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Result of <see cref="AddLibraryRecommendationToAssessmentCommand"/>. When <see cref="Succeeded"/> is
/// false nothing was written and <see cref="Message"/> explains why.
/// </summary>
public record AddLibraryRecommendationToAssessmentResult(bool Succeeded, string Message, Guid? RecommendationId)
{
    /// <summary>A successful result carrying the new assessment recommendation's id.</summary>
    public static AddLibraryRecommendationToAssessmentResult Success(Guid recommendationId, string message) =>
        new(true, message, recommendationId);

    /// <summary>A failed result; nothing was written.</summary>
    public static AddLibraryRecommendationToAssessmentResult Failure(string message) =>
        new(false, message, null);
}
