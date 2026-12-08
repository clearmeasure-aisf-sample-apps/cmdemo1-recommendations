using System.Net;

namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Builds HTML option markup for library reference-list selects.</summary>
public static class RecommendationLibrarySelectOptionsMarkup
{
    /// <summary>Builds option elements for the given reference rows.</summary>
    public static string Build(IReadOnlyList<RecommendationLibraryOption> options, bool includeEmptyOption = false)
    {
        var parts = new List<string>(options.Count + 1);
        if (includeEmptyOption)
        {
            parts.Add("<option value=\"\">(none)</option>");
        }

        foreach (var option in options)
        {
            parts.Add(
                $"<option value=\"{WebUtility.HtmlEncode(option.Key)}\">{WebUtility.HtmlEncode(option.Label)}</option>");
        }

        return string.Concat(parts);
    }
}
