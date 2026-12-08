using System.Globalization;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Detail sections below the client account header.</summary>
internal static class ContractClientDetailSectionsMarkup
{
    internal readonly record struct CsmUiState(Employee[]? ManagerOptions, ContractClientCsmBindings Bindings, string? SaveMessage);

    internal readonly record struct Model(ClientAccountDetailBody Body, CsmUiState Csm);

    internal static void Render(RenderTreeBuilder builder, ref int sequence, Model model)
    {
        ContractClientDetailHeaderMarkup.Render(builder, ref sequence, model.Body.Detail);
        ContractClientCsmEditorMarkup.Render(
            builder,
            ref sequence,
            new ContractClientCsmEditorMarkup.Model(model.Csm.ManagerOptions, model.Csm.Bindings, model.Csm.SaveMessage));
        RenderAssessments(builder, ref sequence, model.Body.Assessments);
        if (model.Body.Detail.Stage.ShowsRecommendationSection && model.Body.Recommendations is not null)
        {
            RenderRecommendations(builder, ref sequence, model.Body.Recommendations);
        }
    }

    private static void RenderAssessments(RenderTreeBuilder builder, ref int sequence, Assessment[] assessments)
    {
        var meta = new ContractClientCardTableMarkup.SectionMeta(
            new ContractClientCardTableMarkup.SectionIdentity(
                ContractClientDetail.Elements.AssessmentsSection,
                ContractClientDetail.Elements.AssessmentRow),
            new ContractClientCardTableMarkup.SectionCopy(
                "Assessments",
                "No assessments yet.",
                "<thead><tr><th>Name</th><th>Status</th><th>Created</th></tr></thead>"));
        var section = new ContractClientCardTableMarkup.Section<Assessment>(meta, assessments);
        ContractClientCardTableMarkup.Render(builder, ref sequence, section, RenderAssessmentRow);
    }

    private static void RenderRecommendations(
        RenderTreeBuilder builder,
        ref int sequence,
        IReadOnlyList<RecommendationsByClient> recommendations)
    {
        var meta = new ContractClientCardTableMarkup.SectionMeta(
            new ContractClientCardTableMarkup.SectionIdentity(
                ContractClientDetail.Elements.RecommendationsSection,
                ContractClientDetail.Elements.RecommendationRow),
            new ContractClientCardTableMarkup.SectionCopy(
                "Client recommendations",
                "No recommendations yet.",
                "<thead><tr><th>Title</th><th>Created</th></tr></thead>"));
        var section = new ContractClientCardTableMarkup.Section<RecommendationsByClient>(meta, recommendations);
        ContractClientCardTableMarkup.Render(builder, ref sequence, section, RenderRecommendationRow);
    }

    private static void RenderAssessmentRow(RenderTreeBuilder builder, ContractClientCardTableMarkup.RenderSequence seq, Assessment assessment)
    {
        builder.OpenElement(seq.Next++, "td");
        builder.AddContent(seq.Next++, assessment.Title);
        builder.CloseElement();
        builder.OpenElement(seq.Next++, "td");
        builder.AddContent(seq.Next++, assessment.Status.ToString());
        builder.CloseElement();
        builder.OpenElement(seq.Next++, "td");
        builder.AddContent(seq.Next++, assessment.CreatedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        builder.CloseElement();
    }

    private static void RenderRecommendationRow(
        RenderTreeBuilder builder,
        ContractClientCardTableMarkup.RenderSequence seq,
        RecommendationsByClient row)
    {
        builder.OpenElement(seq.Next++, "td");
        builder.AddContent(seq.Next++, row.Title);
        builder.CloseElement();
        builder.OpenElement(seq.Next++, "td");
        builder.AddContent(seq.Next++, row.CreatedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        builder.CloseElement();
    }
}
