using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Two-way binding targets for the CSM editor.</summary>
internal readonly record struct ContractClientCsmBindings(
    Guid? SelectedManagerId,
    EventCallback<Guid?> SelectedManagerIdChanged,
    EventCallback SaveClientSuccessManager,
    ComponentBase Owner);
