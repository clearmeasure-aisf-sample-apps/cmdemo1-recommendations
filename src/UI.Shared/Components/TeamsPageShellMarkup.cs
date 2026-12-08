using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Shared page shell used by teams-styled recommendation screens.</summary>
internal static class TeamsPageShellMarkup
{
    internal static void Open(RenderTreeBuilder builder, ref int sequence)
    {
        builder.OpenElement(sequence++, "div");
        builder.AddAttribute(sequence++, "class", "teams-page");
        builder.OpenElement(sequence++, "div");
        builder.AddAttribute(sequence++, "class", "teams-container");
    }

    internal static void Close(RenderTreeBuilder builder)
    {
        builder.CloseElement();
        builder.CloseElement();
    }
}
