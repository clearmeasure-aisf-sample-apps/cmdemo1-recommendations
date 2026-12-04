namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Result of a Recommendation Library write command. When <see cref="Succeeded"/> is false nothing was
/// written and <see cref="Message"/> explains why.
/// </summary>
public record RecommendationResult(bool Succeeded, string Message, Guid? Id)
{
    /// <summary>A successful result carrying the affected recommendation's id.</summary>
    public static RecommendationResult Success(Guid id, string message) => new(true, message, id);

    /// <summary>A failed result; nothing was written.</summary>
    public static RecommendationResult Failure(string message) => new(false, message, null);
}
