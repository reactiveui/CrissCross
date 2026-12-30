// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Presents a consistent no-data, no-results, error, offline, or permission-required state.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "PrimaryActionStates", Name = "PrimaryAction")]
[TemplateVisualState(GroupName = "PrimaryActionStates", Name = "NoPrimaryAction")]
[TemplateVisualState(GroupName = "SecondaryActionStates", Name = "SecondaryAction")]
[TemplateVisualState(GroupName = "SecondaryActionStates", Name = "NoSecondaryAction")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class EmptyState : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Property for <see cref="Model"/>.</summary>
    public static readonly DependencyProperty ModelProperty = DependencyProperty.Register(
        nameof(Model),
        typeof(EmptyStateModel),
        typeof(EmptyState),
        new(null, static (d, _) => ((EmptyState)d).UpdateStates()));

    /// <summary>Initializes a new instance of the <see cref="EmptyState"/> class.</summary>
    public EmptyState() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(EmptyState));

    /// <summary>Gets or sets the empty-state model.</summary>
    public EmptyStateModel? Model
    {
        get => (EmptyStateModel?)GetValue(ModelProperty);
        set => SetValue(ModelProperty, value);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows a button for each action that the model has.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, Model is { HasPrimaryAction: true } ? "PrimaryAction" : "NoPrimaryAction", false);
        _ = VisualStateManager.GoToState(this, Model is { HasSecondaryAction: true } ? "SecondaryAction" : "NoSecondaryAction", false);
    }
}
