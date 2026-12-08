using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Status panel for client account screens.</summary>
internal static class ContractClientStatusMarkup
{
    internal static void Render(RenderTreeBuilder builder, ref int sequence, Enum? testId, string message)
    {
        builder.OpenElement(sequence++, "div");
        builder.AddAttribute(sequence++, "class", "teams-unavailable");
        builder.AddAttribute(sequence++, "role", "status");
        if (testId is not null)
        {
            builder.AddAttribute(sequence++, "data-testid", testId);
        }

        builder.OpenElement(sequence++, "p");
        builder.AddContent(sequence++, message);
        builder.CloseElement();
        builder.CloseElement();
    }
}
