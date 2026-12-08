using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Client success manager editor on S3.</summary>
internal static class ContractClientCsmEditorMarkup
{
    internal readonly record struct Model(Employee[]? ManagerOptions, ContractClientCsmBindings Bindings, string? SaveMessage);

    internal static void Render(RenderTreeBuilder builder, ref int sequence, Model model)
    {
        builder.OpenElement(sequence++, "section");
        builder.AddAttribute(sequence++, "class", "card mb-4");
        builder.AddAttribute(sequence++, "data-testid", ContractClientDetail.Elements.CsmSection);
        builder.AddMarkupContent(sequence++, "<div class=\"card-body\"><h2 class=\"h5\">Client Success Manager</h2>");
        if (model.ManagerOptions is null)
        {
            builder.AddMarkupContent(sequence++, "<p>Loading managers...</p></div>");
            builder.CloseElement();
            return;
        }

        RenderSelect(builder, ref sequence, model);
        RenderSaveButton(builder, ref sequence, model.Bindings);
        RenderSaveMessage(builder, ref sequence, model.SaveMessage);
        builder.AddMarkupContent(sequence++, "</div>");
        builder.CloseElement();
    }

    private static void RenderSelect(RenderTreeBuilder builder, ref int sequence, Model model)
    {
        builder.OpenElement(sequence++, "select");
        builder.AddAttribute(sequence++, "class", "form-select");
        builder.AddAttribute(sequence++, "data-testid", ContractClientDetail.Elements.CsmSelect);
        builder.AddAttribute(sequence++, "value", BindConverter.FormatValue(model.Bindings.SelectedManagerId));
        builder.AddAttribute(
            sequence++,
            "onchange",
            EventCallback.Factory.CreateBinder<Guid?>(
                model.Bindings.Owner,
                value => model.Bindings.SelectedManagerIdChanged.InvokeAsync(value),
                model.Bindings.SelectedManagerId));
        builder.AddMarkupContent(sequence++, "<option value=\"\">— None —</option>");
        foreach (var employee in model.ManagerOptions!)
        {
            builder.OpenElement(sequence++, "option");
            builder.AddAttribute(sequence++, "value", employee.Id);
            builder.AddContent(sequence++, employee.DisplayName);
            builder.CloseElement();
        }

        builder.CloseElement();
    }

    private static void RenderSaveButton(RenderTreeBuilder builder, ref int sequence, ContractClientCsmBindings bindings)
    {
        builder.OpenElement(sequence++, "button");
        builder.AddAttribute(sequence++, "type", "button");
        builder.AddAttribute(sequence++, "class", "btn btn-primary mt-2");
        builder.AddAttribute(sequence++, "data-testid", ContractClientDetail.Elements.SaveCsm);
        builder.AddAttribute(sequence++, "onclick", bindings.SaveClientSuccessManager);
        builder.AddContent(sequence++, "Save");
        builder.CloseElement();
    }

    private static void RenderSaveMessage(RenderTreeBuilder builder, ref int sequence, string? saveMessage)
    {
        if (string.IsNullOrEmpty(saveMessage))
        {
            return;
        }

        builder.OpenElement(sequence++, "p");
        builder.AddAttribute(sequence++, "class", "mt-2");
        builder.AddAttribute(sequence++, "data-testid", ContractClientDetail.Elements.SaveMessage);
        builder.AddContent(sequence++, saveMessage);
        builder.CloseElement();
    }
}
