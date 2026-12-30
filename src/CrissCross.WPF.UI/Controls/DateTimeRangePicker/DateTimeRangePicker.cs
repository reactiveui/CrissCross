// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using CrissCross.ControlRules;
using SystemTimeProvider = System.TimeProvider;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a date/time range picker surface for reports, logs, and dashboard filters.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class DateTimeRangePicker : Control
{
    /// <summary>Property for <see cref="Start"/>.</summary>
    public static readonly DependencyProperty StartProperty = DependencyProperty.Register(
        nameof(Start),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnRangeEndChanged));

    /// <summary>Property for <see cref="End"/>.</summary>
    public static readonly DependencyProperty EndProperty = DependencyProperty.Register(
        nameof(End),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnRangeEndChanged));

    /// <summary>Property for <see cref="CurrentRange"/>.</summary>
    public static readonly DependencyProperty CurrentRangeProperty = DependencyProperty.Register(
        nameof(CurrentRange),
        typeof(DateTimeRange),
        typeof(DateTimeRangePicker),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="DateTimeRangePicker"/> class.</summary>
    public DateTimeRangePicker()
    {
        ApplyRangeCommand = new AlwaysAvailableCommand(_ => ApplyRange());
        ApplyPresetCommand = new AlwaysAvailableCommand(ApplyPreset);
        CurrentRange = CreateRange();
    }

    /// <summary>Fills the inputs from a preset, publishes the range and runs the change command if enabled.</summary>
    /// <param name="preset">A preset enum value or name. Names ignore case. Unrecognized input uses the custom definition.</param>
    public void ApplyPreset(object? preset)
    {
        var choice = DateRangePresets.Choose(preset, ResolveReferenceTime());

        SetCurrentValue(SelectedPresetProperty, choice.Preset);
        SetCurrentValue(RangeLabelProperty, choice.DisplayName);
        SetCurrentValue(StartProperty, choice.Range.Start);
        SetCurrentValue(EndProperty, choice.Range.End);
        EmitRange(choice.Range);
    }

    /// <summary>Refreshes the range snapshot without running the change command.</summary>
    /// <param name="dependencyObject">The picker whose range input changed.</param>
    /// <param name="args">The property change data.</param>
    private static void OnRangeInputChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        _ = args;
        var picker = (DateTimeRangePicker)dependencyObject;

        picker.SetCurrentValue(CurrentRangeProperty, picker.CreateRange());
    }
}
