namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Result of <see cref="CreateAssessmentCommand"/>. When <see cref="Succeeded"/> is false nothing was
/// written and <see cref="Message"/> lists the rules that were broken.
/// </summary>
public record CreateAssessmentResult(bool Succeeded, string Message, Guid? Id);
