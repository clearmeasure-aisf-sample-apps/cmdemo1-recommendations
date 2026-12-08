using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Card section with a simple data table for client account detail.</summary>
internal static class ContractClientCardTableMarkup
{
    internal sealed record SectionIdentity(Enum SectionTestId, Enum RowTestId);

    internal sealed record SectionCopy(string Title, string EmptyMessage, string TableHeaderHtml);

    internal sealed record SectionMeta(SectionIdentity Identity, SectionCopy Copy);

    internal sealed record Section<T>(SectionMeta Meta, IReadOnlyList<T> Rows);

    internal static void Render<T>(
        RenderTreeBuilder builder,
        ref int sequence,
        Section<T> section,
        Action<RenderTreeBuilder, RenderSequence, T> renderRow)
    {
        var seq = new RenderSequence { Next = sequence };
        OpenCard(builder, seq, section.Meta);
        if (section.Rows.Count == 0)
        {
            RenderEmpty(builder, seq, section.Meta.Copy.EmptyMessage);
            sequence = seq.Next;
            return;
        }

        RenderRows(builder, seq, section, renderRow);
        sequence = seq.Next;
    }

    private static void OpenCard(RenderTreeBuilder builder, RenderSequence seq, SectionMeta meta)
    {
        builder.OpenElement(seq.Next++, "section");
        builder.AddAttribute(seq.Next++, "class", "card mb-4");
        builder.AddAttribute(seq.Next++, "data-testid", meta.Identity.SectionTestId);
        builder.AddMarkupContent(seq.Next++, $"<div class=\"card-body\"><h2 class=\"h5\">{meta.Copy.Title}</h2>");
    }

    private static void RenderEmpty(RenderTreeBuilder builder, RenderSequence seq, string emptyMessage)
    {
        builder.AddMarkupContent(seq.Next++, $"<p>{emptyMessage}</p></div>");
        builder.CloseElement();
    }

    private static void RenderRows<T>(
        RenderTreeBuilder builder,
        RenderSequence seq,
        Section<T> section,
        Action<RenderTreeBuilder, RenderSequence, T> renderRow)
    {
        builder.OpenElement(seq.Next++, "table");
        builder.AddAttribute(seq.Next++, "class", "table table-sm");
        builder.AddMarkupContent(seq.Next++, section.Meta.Copy.TableHeaderHtml);
        builder.OpenElement(seq.Next++, "tbody");
        foreach (var row in section.Rows)
        {
            builder.OpenElement(seq.Next++, "tr");
            builder.AddAttribute(seq.Next++, "data-testid", section.Meta.Identity.RowTestId);
            renderRow(builder, seq, row);
            builder.CloseElement();
        }

        builder.CloseElement();
        builder.AddMarkupContent(seq.Next++, "</table></div>");
        builder.CloseElement();
    }

    internal sealed class RenderSequence
    {
        internal int Next { get; set; }
    }
}
