// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using ProcessValueState = CrissCross.Reactive.ProcessValueState;
using ProcessValueStatus = CrissCross.Reactive.ProcessValueStatus;
#else
using ProcessValueState = CrissCross.ProcessValueState;
using ProcessValueStatus = CrissCross.ProcessValueStatus;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a compact industrial process value with range progress and textual condition.</summary>
[DebuggerDisplay("{string.IsNullOrEmpty(Label) ? GetType().Name : $\"{Label}: {DisplayText}\",nq}")]
[TemplateVisualState(GroupName = "StatusStates", Name = "Normal")]
[TemplateVisualState(GroupName = "StatusStates", Name = "Alarm")]
[TemplateVisualState(GroupName = "StatusStates", Name = "BadQuality")]
[TemplateVisualState(GroupName = "StatusStates", Name = "InvalidConfiguration")]
public partial class ProcessValueIndicator : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Initializes static members of the <see cref="ProcessValueIndicator"/> class.</summary>
    static ProcessValueIndicator()
    {
        StateProperty = DependencyProperty.Register(
            nameof(State),
            typeof(ProcessValueState),
            typeof(ProcessValueIndicator),
            new(null, OnStateChanged));

        LabelProperty = CreateReadOnlyProperty(nameof(Label), typeof(string), CrissCross.ControlRules.ProcessValueSnapshots.Empty.Label);
        DisplayTextProperty = CreateReadOnlyProperty(nameof(DisplayText), typeof(string), CrissCross.ControlRules.ProcessValueSnapshots.Empty.DisplayText);
        StatusTextProperty = CreateReadOnlyProperty(nameof(StatusText), typeof(string), CrissCross.ControlRules.ProcessValueSnapshots.Empty.StatusText);
        PercentageProperty = CreateReadOnlyProperty(nameof(Percentage), typeof(double), CrissCross.ControlRules.ProcessValueSnapshots.Empty.Percentage);
        NormalizedValueProperty = CreateReadOnlyProperty(nameof(NormalizedValue), typeof(double), CrissCross.ControlRules.ProcessValueSnapshots.Empty.NormalizedValue);
        HasValidValueProperty = CreateReadOnlyProperty(nameof(HasValidValue), typeof(bool), CrissCross.ControlRules.ProcessValueSnapshots.Empty.HasValidValue);
        IsAlarmProperty = CreateReadOnlyProperty(nameof(IsAlarm), typeof(bool), CrissCross.ControlRules.ProcessValueSnapshots.Empty.IsAlarm);
        StatusProperty = CreateReadOnlyProperty(nameof(Status), typeof(ProcessValueStatus), CrissCross.ControlRules.ProcessValueSnapshots.Empty.Status);
    }

    /// <summary>Initializes a new instance of the <see cref="ProcessValueIndicator"/> class.</summary>
    public ProcessValueIndicator() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ProcessValueIndicator));

    /// <summary>Gets the visual state of a process value.</summary>
    /// <param name="status">The status of the value.</param>
    /// <param name="isAlarm">Whether the value is in alarm.</param>
    /// <returns>The state name. Bad quality and an invalid range go before an alarm.</returns>
    internal static string GetStatusState(ProcessValueStatus status, bool isAlarm) => status switch
    {
        ProcessValueStatus.BadQuality => nameof(ProcessValueStatus.BadQuality),
        ProcessValueStatus.InvalidConfiguration => nameof(ProcessValueStatus.InvalidConfiguration),
        _ => isAlarm ? "Alarm" : "Normal",
    };

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Registers a property that only the indicator sets.</summary>
    /// <param name="propertyName">The dependency property name.</param>
    /// <param name="propertyType">The dependency property value type.</param>
    /// <param name="defaultValue">The dependency property default value.</param>
    /// <returns>The registered property.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DependencyProperty CreateReadOnlyProperty(
        string propertyName,
        Type propertyType,
        object defaultValue) =>
        DependencyProperty.Register(
            propertyName,
            propertyType,
            typeof(ProcessValueIndicator),
            new(defaultValue));

    /// <summary>Handles changes to the <see cref="State"/> dependency property.</summary>
    /// <param name="dependencyObject">The dependency object that received the state.</param>
    /// <param name="args">The dependency property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnStateChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args) =>
        ((ProcessValueIndicator)dependencyObject).OnStateChanged((ProcessValueState?)args.NewValue);

    /// <summary>Applies the projected values from a process value state.</summary>
    /// <param name="state">The process value state snapshot.</param>
    private void ApplyState(ProcessValueState state)
    {
        SetValue(LabelProperty, state.Label);
        SetValue(DisplayTextProperty, state.DisplayText);
        SetValue(StatusTextProperty, state.StatusText);
        SetValue(PercentageProperty, state.Percentage);
        SetValue(NormalizedValueProperty, state.NormalizedValue);
        SetValue(HasValidValueProperty, state.HasValidValue);
        SetValue(IsAlarmProperty, state.IsAlarm);
        SetValue(StatusProperty, state.Status);
        UpdateStates();
    }

    /// <summary>Colors the bar and the status text.</summary>
    private void UpdateStates() => _ = VisualStateManager.GoToState(this, GetStatusState(Status, IsAlarm), false);
}
