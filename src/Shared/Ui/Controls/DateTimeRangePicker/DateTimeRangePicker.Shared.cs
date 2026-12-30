// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;
using SystemTimeProvider = System.TimeProvider;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Globalization;
using System.Windows.Controls;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Globalization;
using System.Windows.Controls;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class DateTimeRangePicker
{
#if NET
    /// <summary>Property for <see cref="StartDay"/>.</summary>
    public static readonly DependencyProperty StartDayProperty = DependencyProperty.Register(
        nameof(StartDay),
        typeof(DateOnly?),
        typeof(DateTimeRangePicker),
        DayMetadata(static (d, e) => ((DateTimeRangePicker)d).SelectStartDay((DateOnly?)e.NewValue)));

    /// <summary>Property for <see cref="EndDay"/>.</summary>
    public static readonly DependencyProperty EndDayProperty = DependencyProperty.Register(
        nameof(EndDay),
        typeof(DateOnly?),
        typeof(DateTimeRangePicker),
        DayMetadata(static (d, e) => ((DateTimeRangePicker)d).SelectEndDay((DateOnly?)e.NewValue)));
#endif

    /// <summary>Property for <see cref="SelectedPreset"/>.</summary>
    public static readonly DependencyProperty SelectedPresetProperty = DependencyProperty.Register(
        nameof(SelectedPreset),
        typeof(DateTimeRangePreset),
        typeof(DateTimeRangePicker),
        new(DateTimeRangePreset.Custom, OnRangeInputChanged));

    /// <summary>Property for <see cref="RangeLabel"/>.</summary>
    public static readonly DependencyProperty RangeLabelProperty = DependencyProperty.Register(
        nameof(RangeLabel),
        typeof(string),
        typeof(DateTimeRangePicker),
        new(null, OnRangeInputChanged));

    /// <summary>Property for <see cref="ReferenceTime"/>.</summary>
    public static readonly DependencyProperty ReferenceTimeProperty = DependencyProperty.Register(
        nameof(ReferenceTime),
        typeof(DateTimeOffset),
        typeof(DateTimeRangePicker),
        new(default(DateTimeOffset)));

    /// <summary>Property for <see cref="RangeChangedCommand"/>.</summary>
    public static readonly DependencyProperty RangeChangedCommandProperty = DependencyProperty.Register(
        nameof(RangeChangedCommand),
        typeof(ICommand),
        typeof(DateTimeRangePicker),
        new(null));

    /// <summary>Gets or sets the clock used to resolve relative presets when no reference time is supplied.</summary>
    /// <value>The clock to use. The default is the system clock.</value>
    public SystemTimeProvider TimeProvider { get; set; } = SystemTimeProvider.System;

    /// <summary>Gets or sets the lower boundary of the selected range, if supplied.</summary>
    public DateTimeOffset? Start
    {
        get => (DateTimeOffset?)GetValue(StartProperty);
        set => SetValue(StartProperty, value);
    }

    /// <summary>Gets or sets the upper boundary of the selected range, if supplied.</summary>
    public DateTimeOffset? End
    {
        get => (DateTimeOffset?)GetValue(EndProperty);
        set => SetValue(EndProperty, value);
    }

#if NET
    /// <summary>Gets or sets the day the range starts on, by the clock time of <see cref="Start"/>.</summary>
    /// <value>The first day, or <see langword="null"/> when the range has no start. A new day keeps the time of day of <see cref="Start"/>, or starts at midnight.</value>
    public DateOnly? StartDay
    {
        get => (DateOnly?)GetValue(StartDayProperty);
        set => SetValue(StartDayProperty, value);
    }

    /// <summary>Gets or sets the day the range ends on, by the clock time of <see cref="End"/>.</summary>
    /// <value>The last day, or <see langword="null"/> when the range has no end. A new day keeps the time of day of <see cref="End"/>, or is covered to its last moment.</value>
    public DateOnly? EndDay
    {
        get => (DateOnly?)GetValue(EndDayProperty);
        set => SetValue(EndDayProperty, value);
    }
#endif

    /// <summary>Gets or sets the range snapshot. The picker refreshes it when a range input changes.</summary>
    public DateTimeRange? CurrentRange
    {
        get => (DateTimeRange?)GetValue(CurrentRangeProperty);
        set => SetValue(CurrentRangeProperty, value);
    }

    /// <summary>Gets or sets the selected preset used to resolve the range.</summary>
    public DateTimeRangePreset SelectedPreset
    {
        get => (DateTimeRangePreset)GetValue(SelectedPresetProperty);
        set => SetValue(SelectedPresetProperty, value);
    }

    /// <summary>Gets or sets the optional custom label used when formatting the range.</summary>
    public string? RangeLabel
    {
        get => (string?)GetValue(RangeLabelProperty);
        set => SetValue(RangeLabelProperty, value);
    }

    /// <summary>Gets or sets the time used to resolve relative presets.</summary>
    /// <value>Use the default value to obtain the local time from the configured clock.</value>
    public DateTimeOffset ReferenceTime
    {
        get => (DateTimeOffset)GetValue(ReferenceTimeProperty);
        set => SetValue(ReferenceTimeProperty, value);
    }

    /// <summary>Gets or sets the command invoked after the control emits a range.</summary>
    public ICommand? RangeChangedCommand
    {
        get => (ICommand?)GetValue(RangeChangedCommandProperty);
        set => SetValue(RangeChangedCommandProperty, value);
    }

    /// <summary>Gets the command that applies the current custom range values.</summary>
    public ICommand ApplyRangeCommand { get; }

    /// <summary>Gets the command that applies a named range preset.</summary>
    public ICommand ApplyPresetCommand { get; }

    /// <summary>Creates a range from the input fields without running the change command.</summary>
    /// <returns>A snapshot of the start, end, selected preset and label.</returns>
    public DateTimeRange CreateRange() => new(Start, End, SelectedPreset, RangeLabel);

    /// <summary>Publishes the current range and runs the change command if it accepts the range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyRange() => EmitRange(CreateRange());

#if NET
    /// <summary>Shows a new start or end as a day, then refreshes the range snapshot.</summary>
    /// <param name="dependencyObject">The picker whose start or end changed.</param>
    /// <param name="args">The property change data.</param>
    private static void OnRangeEndChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        ((DateTimeRangePicker)dependencyObject).ShowDays();
        OnRangeInputChanged(dependencyObject, args);
    }

#if CRISSCROSS_WINUI
    /// <summary>Makes the metadata of a day of the range.</summary>
    /// <param name="changed">What runs when the day changes.</param>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata DayMetadata(PropertyChangedCallback changed) => new(null, changed);
#else
    /// <summary>Makes the metadata of a day of the range, which binds two ways as <see cref="Start"/> and <see cref="End"/> do.</summary>
    /// <param name="changed">What runs when the day changes.</param>
    /// <returns>The metadata.</returns>
    private static FrameworkPropertyMetadata DayMetadata(PropertyChangedCallback changed) =>
        new(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, changed);
#endif
#else
    /// <summary>Refreshes the range snapshot when the start or the end changes.</summary>
    /// <param name="dependencyObject">The picker whose start or end changed.</param>
    /// <param name="args">The property change data.</param>
    private static void OnRangeEndChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args) =>
        OnRangeInputChanged(dependencyObject, args);
#endif

    /// <summary>Stores the submitted range and passes it to the change command when allowed.</summary>
    /// <param name="range">The range snapshot to publish.</param>
    private void EmitRange(DateTimeRange range)
    {
        CurrentRange = range;
        _ = CommandExecution.TryExecute(RangeChangedCommand, range);
    }

    /// <summary>Chooses the reference time for a preset.</summary>
    /// <returns>The supplied reference time or the clock's local time when none is supplied.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private DateTimeOffset ResolveReferenceTime() => DateRangePresets.ReferenceTime(ReferenceTime, TimeProvider);

#if NET
    /// <summary>Copies the days of <see cref="Start"/> and <see cref="End"/> to <see cref="StartDay"/> and <see cref="EndDay"/>.</summary>
    private void ShowDays()
    {
        SetInput(StartDayProperty, PickerDayAndTime.DayOf(Start));
        SetInput(EndDayProperty, PickerDayAndTime.DayOf(End));
    }

    /// <summary>Moves <see cref="Start"/> to a day, unless that is the day it is on.</summary>
    /// <param name="day">The first day of the range, or null for a range with no start.</param>
    private void SelectStartDay(DateOnly? day)
    {
        // The start reports its own day back here, which must not move it again.
        if (Nullable.Equals(day, PickerDayAndTime.DayOf(Start)))
        {
            return;
        }

        SetInput(StartProperty, PickerDayAndTime.WithDay(Start, day, TimeZoneInfo.Local));
    }

    /// <summary>Moves <see cref="End"/> to a day, unless that is the day it is on.</summary>
    /// <param name="day">The last day of the range, or null for a range with no end.</param>
    private void SelectEndDay(DateOnly? day)
    {
        // The end reports its own day back here, which must not move it again.
        if (Nullable.Equals(day, PickerDayAndTime.DayOf(End)))
        {
            return;
        }

        SetInput(EndProperty, PickerDayAndTime.WithLastDay(End, day, TimeZoneInfo.Local));
    }

    /// <summary>Sets a range input the way the picker sets its own values, so a binding on it stays.</summary>
    /// <param name="property">The property to set.</param>
    /// <param name="value">The new value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetInput(DependencyProperty property, object? value) =>
#if CRISSCROSS_WINUI
        SetValue(property, value);
#else
        SetCurrentValue(property, value);
#endif
#endif
}
