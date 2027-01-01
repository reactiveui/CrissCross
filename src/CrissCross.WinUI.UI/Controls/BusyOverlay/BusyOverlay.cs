// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows that part of a view is busy without replacing its content or changing its layout.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "BusyStates", Name = "Busy")]
[TemplateVisualState(GroupName = "BusyStates", Name = "Idle")]
[TemplateVisualState(GroupName = "CancelStates", Name = "Cancellable")]
[TemplateVisualState(GroupName = "CancelStates", Name = "NotCancellable")]
[TemplatePart(Name = ProgressRingPart, Type = typeof(ProgressRing))]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class BusyOverlay : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Property for <see cref="Operation"/>.</summary>
    public static readonly DependencyProperty OperationProperty = DependencyProperty.Register(
        nameof(Operation),
        typeof(BusyOperation),
        typeof(BusyOverlay),
        new(null, OnOperationChanged));

    /// <summary>Property for <see cref="IsBusy"/>.</summary>
    public static readonly DependencyProperty IsBusyProperty = DependencyProperty.Register(
        nameof(IsBusy),
        typeof(bool),
        typeof(BusyOverlay),
        new(false, static (d, _) => ((BusyOverlay)d).UpdateStates()));

    /// <summary>The name of the ring that shows the progress.</summary>
    private const string ProgressRingPart = "PART_ProgressRing";

    /// <summary>The highest value of the ring.</summary>
    private const double RingMaximum = 100D;

    /// <summary>The values that change.</summary>
    private BusyOverlayState _state;

    /// <summary>Initializes a new instance of the <see cref="BusyOverlay"/> class.</summary>
    public BusyOverlay() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(BusyOverlay));

    /// <summary>Gets or sets the operation shown by the overlay.</summary>
    /// <value>The operation, or null if there is none. Assigning an operation sets <see cref="IsBusy"/> to its active state at that time.</value>
    public BusyOperation? Operation
    {
        get => (BusyOperation?)GetValue(OperationProperty);
        set => SetValue(OperationProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the overlay is visible.</summary>
    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, BooleanBoxes.Of(value));
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with { Ring = GetTemplateChild(ProgressRingPart) as ProgressRing };
        UpdateStates();
    }

    /// <summary>Updates the overlay's visibility when the operation is replaced.</summary>
    /// <param name="dependencyObject">The overlay whose operation changed.</param>
    /// <param name="args">The change data containing the new operation, if one was assigned.</param>
    private static void OnOperationChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var overlay = (BusyOverlay)dependencyObject;
        overlay.IsBusy = args.NewValue is BusyOperation operation && operation.IsActive;
        overlay.UpdateStates();
    }

    /// <summary>Shows or hides the overlay, its progress and its cancel button.</summary>
    private void UpdateStates()
    {
        var operation = Operation;
        _ = VisualStateManager.GoToState(this, IsBusy ? "Busy" : "Idle", false);
        _ = VisualStateManager.GoToState(this, operation is { IsCancellable: true } ? "Cancellable" : "NotCancellable", false);
        if (_state.Ring is null)
        {
            return;
        }

        // The ring turns only while it is visible, because its animation runs on the UI thread.
        var isDeterminate = operation is { IsDeterminate: true };
        _state.Ring.IsIndeterminate = IsBusy && !isDeterminate;
        _state.Ring.Progress = isDeterminate ? operation!.Progress!.Value * RingMaximum : 0D;
    }
}
