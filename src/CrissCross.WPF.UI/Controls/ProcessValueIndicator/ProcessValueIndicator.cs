// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using ProcessValueState = CrissCross.Reactive.ProcessValueState;
using ProcessValueStatus = CrissCross.Reactive.ProcessValueStatus;
#else
using ProcessValueState = CrissCross.ProcessValueState;
using ProcessValueStatus = CrissCross.ProcessValueStatus;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a compact industrial process value with range progress and textual condition.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ProcessValueIndicator : System.Windows.Controls.Control
{
    /// <summary>Stores the read-only dependency property key for <see cref="Label"/>.</summary>
    private static readonly DependencyPropertyKey LabelPropertyKey;

    /// <summary>Stores the read-only dependency property key for <see cref="DisplayText"/>.</summary>
    private static readonly DependencyPropertyKey DisplayTextPropertyKey;

    /// <summary>Stores the read-only dependency property key for <see cref="StatusText"/>.</summary>
    private static readonly DependencyPropertyKey StatusTextPropertyKey;

    /// <summary>Stores the read-only dependency property key for <see cref="Percentage"/>.</summary>
    private static readonly DependencyPropertyKey PercentagePropertyKey;

    /// <summary>Stores the read-only dependency property key for <see cref="NormalizedValue"/>.</summary>
    private static readonly DependencyPropertyKey NormalizedValuePropertyKey;

    /// <summary>Stores the read-only dependency property key for <see cref="HasValidValue"/>.</summary>
    private static readonly DependencyPropertyKey HasValidValuePropertyKey;

    /// <summary>Stores the read-only dependency property key for <see cref="IsAlarm"/>.</summary>
    private static readonly DependencyPropertyKey IsAlarmPropertyKey;

    /// <summary>Stores the read-only dependency property key for <see cref="Status"/>.</summary>
    private static readonly DependencyPropertyKey StatusPropertyKey;

    /// <summary>Initializes static members of the <see cref="ProcessValueIndicator"/> class.</summary>
    static ProcessValueIndicator()
    {
        StateProperty = DependencyProperty.Register(
            nameof(State),
            typeof(ProcessValueState),
            typeof(ProcessValueIndicator),
            new FrameworkPropertyMetadata(null, OnStateChanged));

        LabelPropertyKey = CreateReadOnlyProperty(nameof(Label), typeof(string), CrissCross.ControlRules.ProcessValueSnapshots.Empty.Label);
        LabelProperty = LabelPropertyKey.DependencyProperty;
        DisplayTextPropertyKey = CreateReadOnlyProperty(nameof(DisplayText), typeof(string), CrissCross.ControlRules.ProcessValueSnapshots.Empty.DisplayText);
        DisplayTextProperty = DisplayTextPropertyKey.DependencyProperty;
        StatusTextPropertyKey = CreateReadOnlyProperty(nameof(StatusText), typeof(string), CrissCross.ControlRules.ProcessValueSnapshots.Empty.StatusText);
        StatusTextProperty = StatusTextPropertyKey.DependencyProperty;
        PercentagePropertyKey = CreateReadOnlyProperty(nameof(Percentage), typeof(double), CrissCross.ControlRules.ProcessValueSnapshots.Empty.Percentage);
        PercentageProperty = PercentagePropertyKey.DependencyProperty;
        NormalizedValuePropertyKey = CreateReadOnlyProperty(nameof(NormalizedValue), typeof(double), CrissCross.ControlRules.ProcessValueSnapshots.Empty.NormalizedValue);
        NormalizedValueProperty = NormalizedValuePropertyKey.DependencyProperty;
        HasValidValuePropertyKey = CreateReadOnlyProperty(nameof(HasValidValue), typeof(bool), CrissCross.ControlRules.ProcessValueSnapshots.Empty.HasValidValue);
        HasValidValueProperty = HasValidValuePropertyKey.DependencyProperty;
        IsAlarmPropertyKey = CreateReadOnlyProperty(nameof(IsAlarm), typeof(bool), CrissCross.ControlRules.ProcessValueSnapshots.Empty.IsAlarm);
        IsAlarmProperty = IsAlarmPropertyKey.DependencyProperty;
        StatusPropertyKey = CreateReadOnlyProperty(nameof(Status), typeof(ProcessValueStatus), CrissCross.ControlRules.ProcessValueSnapshots.Empty.Status);
        StatusProperty = StatusPropertyKey.DependencyProperty;

        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(ProcessValueIndicator),
            new FrameworkPropertyMetadata(typeof(ProcessValueIndicator)));
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    internal string DebuggerDisplay => string.IsNullOrEmpty(Label) ? GetType().Name : $"{Label}: {DisplayText}";

    /// <summary>Creates a read-only dependency property key with shared owner metadata.</summary>
    /// <param name="propertyName">The dependency property name.</param>
    /// <param name="propertyType">The dependency property value type.</param>
    /// <param name="defaultValue">The dependency property default value.</param>
    /// <returns>The registered read-only dependency property key.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DependencyPropertyKey CreateReadOnlyProperty(
        string propertyName,
        Type propertyType,
        object defaultValue) =>
        DependencyProperty.RegisterReadOnly(
            propertyName,
            propertyType,
            typeof(ProcessValueIndicator),
            new FrameworkPropertyMetadata(defaultValue));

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
        SetValue(LabelPropertyKey, state.Label);
        SetValue(DisplayTextPropertyKey, state.DisplayText);
        SetValue(StatusTextPropertyKey, state.StatusText);
        SetValue(PercentagePropertyKey, state.Percentage);
        SetValue(NormalizedValuePropertyKey, state.NormalizedValue);
        SetValue(HasValidValuePropertyKey, state.HasValidValue);
        SetValue(IsAlarmPropertyKey, state.IsAlarm);
        SetValue(StatusPropertyKey, state.Status);
    }
}
