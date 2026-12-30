// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control for picking a date and time range, for use in reports, logs and dashboard filters.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimeRangePicker: {Start}")]
public class DateTimeRangePicker : TemplatedControl
{
    /// <summary>Identifies the <see cref="Start"/> styled property, which binds two ways by default.</summary>
    public static readonly StyledProperty<DateTimeOffset?> StartProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeOffset?
    >(nameof(Start), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="End"/> styled property, which binds two ways by default.</summary>
    public static readonly StyledProperty<DateTimeOffset?> EndProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeOffset?
    >(nameof(End), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="StartDay"/> styled property, which binds two ways by default.</summary>
    public static readonly StyledProperty<DateOnly?> StartDayProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateOnly?
    >(nameof(StartDay), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="EndDay"/> styled property, which binds two ways by default.</summary>
    public static readonly StyledProperty<DateOnly?> EndDayProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateOnly?
    >(nameof(EndDay), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="CurrentRange"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeRange?> CurrentRangeProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeRange?
    >(nameof(CurrentRange));

    /// <summary>Identifies the <see cref="SelectedPreset"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeRangePreset> SelectedPresetProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeRangePreset
    >(nameof(SelectedPreset), DateTimeRangePreset.Custom);

    /// <summary>Identifies the <see cref="RangeLabel"/> styled property.</summary>
    public static readonly StyledProperty<string?> RangeLabelProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        string?
    >(nameof(RangeLabel));

    /// <summary>Identifies the <see cref="ReferenceTime"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeOffset> ReferenceTimeProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeOffset
    >(nameof(ReferenceTime));

    /// <summary>Identifies the <see cref="RangeChangedCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> RangeChangedCommandProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        ICommand?
    >(nameof(RangeChangedCommand));

    /// <summary>Initializes a new instance of the <see cref="DateTimeRangePicker"/> class.</summary>
    public DateTimeRangePicker()
    {
        ApplyRangeCommand = new AlwaysAvailableCommand(_ => ApplyRange());
        ApplyPresetCommand = new AlwaysAvailableCommand(ApplyPreset);
        CurrentRange = CreateRange();
    }

    /// <summary>Gets or sets the start of the selected range. It may be null. Changing it rebuilds <see cref="CurrentRange"/>.</summary>
    public DateTimeOffset? Start
    {
        get => GetValue(StartProperty);
        set => SetValue(StartProperty, value);
    }

    /// <summary>Gets or sets the end of the selected range. It may be null. Changing it rebuilds <see cref="CurrentRange"/>.</summary>
    public DateTimeOffset? End
    {
        get => GetValue(EndProperty);
        set => SetValue(EndProperty, value);
    }

    /// <summary>Gets or sets the day the range starts on, by the clock time of <see cref="Start"/>.</summary>
    /// <value>The first day, or <see langword="null"/> when the range has no start. A new day keeps the time of day of <see cref="Start"/>, or starts at midnight.</value>
    public DateOnly? StartDay
    {
        get => GetValue(StartDayProperty);
        set => SetValue(StartDayProperty, value);
    }

    /// <summary>Gets or sets the day the range ends on, by the clock time of <see cref="End"/>.</summary>
    /// <value>The last day, or <see langword="null"/> when the range has no end. A new day keeps the time of day of <see cref="End"/>, or is covered to its last moment.</value>
    public DateOnly? EndDay
    {
        get => GetValue(EndDayProperty);
        set => SetValue(EndDayProperty, value);
    }

    /// <summary>Gets or sets the current range, built from <see cref="Start"/>, <see cref="End"/>, <see cref="SelectedPreset"/> and <see cref="RangeLabel"/>.</summary>
    public DateTimeRange? CurrentRange
    {
        get => GetValue(CurrentRangeProperty);
        set => SetValue(CurrentRangeProperty, value);
    }

    /// <summary>
    /// Gets or sets the selected preset. A preset is a named range, such as today or this month. The default is <see cref="DateTimeRangePreset.Custom"/>.
    /// Setting this property does not change <see cref="Start"/> or <see cref="End"/>; use <see cref="ApplyPreset"/> for that.
    /// </summary>
    public DateTimeRangePreset SelectedPreset
    {
        get => GetValue(SelectedPresetProperty);
        set => SetValue(SelectedPresetProperty, value);
    }

    /// <summary>Gets or sets an optional label used when formatting the range. <see cref="ApplyPreset"/> replaces it with the preset's display name.</summary>
    public string? RangeLabel
    {
        get => GetValue(RangeLabelProperty);
        set => SetValue(RangeLabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the point in time used to calculate relative presets.
    /// If you leave it at the default value, the control uses the local time from <see cref="TimeProvider"/>.
    /// </summary>
    public DateTimeOffset ReferenceTime
    {
        get => GetValue(ReferenceTimeProperty);
        set => SetValue(ReferenceTimeProperty, value);
    }

    /// <summary>Gets or sets the clock used when no <see cref="ReferenceTime"/> is supplied. The default is the system clock.</summary>
    /// <exception cref="ArgumentNullException">The value being set is null.</exception>
    public TimeProvider TimeProvider
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    } = TimeProvider.System;

    /// <summary>Gets or sets the command run when a range is applied. The command parameter is the <see cref="DateTimeRange"/>.</summary>
    public ICommand? RangeChangedCommand
    {
        get => GetValue(RangeChangedCommandProperty);
        set => SetValue(RangeChangedCommandProperty, value);
    }

    /// <summary>Gets the command that calls <see cref="ApplyRange"/>. It can always run and ignores its parameter.</summary>
    public ICommand ApplyRangeCommand { get; }

    /// <summary>Gets the command that passes its parameter to <see cref="ApplyPreset"/>. It can always run.</summary>
    public ICommand ApplyPresetCommand { get; }

    /// <summary>Creates a range from the current picker values. It does not run any command.</summary>
    /// <returns>A new range with the current start, end, preset and label.</returns>
    public DateTimeRange CreateRange() => new(Start, End, SelectedPreset, RangeLabel);

    /// <summary>Stores the current picker values in <see cref="CurrentRange"/> and passes the range to <see cref="RangeChangedCommand"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyRange() => EmitRange(CreateRange());

    /// <summary>
    /// Applies a preset. It updates <see cref="SelectedPreset"/>, <see cref="RangeLabel"/>, <see cref="Start"/> and <see cref="End"/>.
    /// It then passes the new range to <see cref="RangeChangedCommand"/>.
    /// </summary>
    /// <param name="preset">
    /// A <see cref="DateTimeRangePreset"/> value or its name, ignoring case. Null or an unknown name means <see cref="DateTimeRangePreset.Custom"/>.
    /// </param>
    public void ApplyPreset(object? preset)
    {
        var choice = DateRangePresets.Choose(preset, DateRangePresets.ReferenceTime(ReferenceTime, TimeProvider));

        SelectedPreset = choice.Preset;
        RangeLabel = choice.DisplayName;
        Start = choice.Range.Start;
        End = choice.Range.End;
        EmitRange(choice.Range);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property == StartDayProperty)
        {
            SelectStartDay();
            return;
        }

        if (change.Property == EndDayProperty)
        {
            SelectEndDay();
            return;
        }

        if (
            change.Property != StartProperty
            && change.Property != EndProperty
            && change.Property != SelectedPresetProperty
            && change.Property != RangeLabelProperty)
        {
            return;
        }

        SetCurrentValue(StartDayProperty, PickerDayAndTime.DayOf(Start));
        SetCurrentValue(EndDayProperty, PickerDayAndTime.DayOf(End));
        CurrentRange = CreateRange();
    }

    /// <summary>Moves <see cref="Start"/> to the chosen day, unless that is the day it is on.</summary>
    private void SelectStartDay()
    {
        // The start reports its own day back here, which must not move it again.
        if (Nullable.Equals(StartDay, PickerDayAndTime.DayOf(Start)))
        {
            return;
        }

        SetCurrentValue(StartProperty, PickerDayAndTime.WithDay(Start, StartDay, TimeZoneInfo.Local));
    }

    /// <summary>Moves <see cref="End"/> to the chosen day, unless that is the day it is on.</summary>
    private void SelectEndDay()
    {
        // The end reports its own day back here, which must not move it again.
        if (Nullable.Equals(EndDay, PickerDayAndTime.DayOf(End)))
        {
            return;
        }

        SetCurrentValue(EndProperty, PickerDayAndTime.WithLastDay(End, EndDay, TimeZoneInfo.Local));
    }

    /// <summary>Stores a range in <see cref="CurrentRange"/> and runs <see cref="RangeChangedCommand"/> if it can run.</summary>
    /// <param name="range">The range to store and send.</param>
    private void EmitRange(DateTimeRange range)
    {
        CurrentRange = range;
        _ = CommandExecution.TryExecute(RangeChangedCommand, range);
    }
}
