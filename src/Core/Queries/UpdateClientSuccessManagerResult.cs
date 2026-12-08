namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Outcome of <see cref="UpdateClientSuccessManagerCommand"/>.</summary>
public sealed record UpdateClientSuccessManagerResult(bool Success, string Message);
