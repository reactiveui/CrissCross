// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Displays and edits a shared date/time range snapshot.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimeRangePicker: {Range}")]
public class DateTimeRangePicker : ContentView
{
    /// <summary>Bindable property for <see cref="Range"/>.</summary>
    public static readonly BindableProperty RangeProperty = BindableProperty.Create(
        nameof(Range),
        typeof(DateTimeRange),
        typeof(DateTimeRangePicker),
        propertyChanged: static (bindable, _, newValue) => ((DateTimeRangePicker)bindable).OnRangeChanged((DateTimeRange?)newValue));

    /// <summary>Bindable property for <see cref="ApplyRangeCommand"/>.</summary>
    public static readonly BindableProperty ApplyRangeCommandProperty = BindableProperty.Create(
        nameof(ApplyRangeCommand),
        typeof(ICommand),
        typeof(DateTimeRangePicker),
        propertyChanged: static (bindable, oldValue, newValue) =>
            ((DateTimeRangePicker)bindable).OnApplyRangeCommandChanged((ICommand?)oldValue, (ICommand?)newValue));

    /// <summary>Provides spacing for the composed range picker rows.</summary>
    private const double LayoutSpacing = 8;

    /// <summary>Displays the current range summary or validation message.</summary>
    private readonly Label _summaryLabel = CreateSummaryLabel();

    /// <summary>Edits the start date.</summary>
    private readonly DatePicker _startDatePicker = new();

    /// <summary>Edits the start time.</summary>
    private readonly TimePicker _startTimePicker = new();

    /// <summary>Edits the end date.</summary>
    private readonly DatePicker _endDatePicker = new();

    /// <summary>Edits the end time.</summary>
    private readonly TimePicker _endTimePicker = new();

    /// <summary>Applies the current draft range.</summary>
    private readonly Button _applyButton = new() { Text = "Apply range" };

    /// <summary>Gates range application against current validation and command availability.</summary>
    private readonly Command _applyCommand;

    /// <summary>What changes as the control is used.</summary>
    private RangePickerState _state;

    /// <summary>Initializes a new instance of the <see cref="DateTimeRangePicker"/> class.</summary>
    public DateTimeRangePicker()
    {
        _applyCommand = new(ExecuteCurrentRange, CanApplyCurrentRange);
        _startDatePicker.DateSelected += OnDraftChanged;
        _endDatePicker.DateSelected += OnDraftChanged;
        _startTimePicker.PropertyChanged += OnTimePickerPropertyChanged;
        _endTimePicker.PropertyChanged += OnTimePickerPropertyChanged;
        _applyButton.Command = _applyCommand;
        _applyButton.SetDynamicResource(Button.BackgroundColorProperty, "CrissCrossAccentColor");
        _applyButton.SetDynamicResource(Button.TextColorProperty, "CrissCrossAccentTextColor");
        Content = CreateLayout();
        ApplyRange(Range);
        Loaded += OnControlLoaded;
        Unloaded += OnControlUnloaded;
    }

    /// <summary>Gets or sets the shared CrissCross state projected by this control.</summary>
    public DateTimeRange? Range
    {
        get => (DateTimeRange?)GetValue(RangeProperty);
        set => SetValue(RangeProperty, value);
    }

    /// <summary>Gets or sets the command invoked by the control surface.</summary>
    public ICommand? ApplyRangeCommand
    {
        get => (ICommand?)GetValue(ApplyRangeCommandProperty);
        set => SetValue(ApplyRangeCommandProperty, value);
    }

    /// <summary>Applies the current date/time draft through <see cref="ApplyRangeCommand"/> when valid.</summary>
    /// <returns><c>true</c> when a valid range command was invoked; otherwise, <c>false</c>.</returns>
    public bool ApplyCurrentRange()
    {
        var range = CreateRangeFromInputs();
        _state = _state with { IsStoringInputs = true };
        try
        {
            Range = range;
        }
        finally
        {
            _state = _state with { IsStoringInputs = false };
        }

        return range.IsValid && CommandExecution.TryExecute(ApplyRangeCommand, range);
    }

    /// <summary>Combines a selected local date and time without inventing missing input.</summary>
    /// <param name="date">The selected date.</param>
    /// <param name="time">The selected time.</param>
    /// <param name="offset">The existing endpoint offset, when supplied.</param>
    /// <param name="zone">The time zone that supplies the offset of a new endpoint.</param>
    /// <returns>The selected endpoint, or null for incomplete input.</returns>
    internal static DateTimeOffset? CreateEndpoint(DateTime? date, TimeSpan? time, TimeSpan? offset, TimeZoneInfo zone)
    {
        if (date is null || time is null)
        {
            return null;
        }

        var localDateTime = DateOnly.FromDateTime(date.Value).ToDateTime(TimeOnly.FromTimeSpan(time.Value));
        return offset is { } kept ? new(localDateTime, kept) : CrissCross.ControlRules.LocalDateTimes.WithOffset(localDateTime, zone);
    }

    /// <summary>Creates a command availability handler that does not keep its target in memory.</summary>
    /// <typeparam name="T">The target type.</typeparam>
    /// <param name="target">The weak reference to the target.</param>
    /// <param name="refresh">The refresh to run while the target is alive.</param>
    /// <returns>The event handler.</returns>
    internal static EventHandler CreateWeakHandler<T>(WeakReference<T> target, Action<T> refresh)
        where T : class => (_, _) =>
    {
        if (!target.TryGetTarget(out var alive))
        {
            return;
        }

        refresh(alive);
    };

    /// <summary>Creates the bold summary label.</summary>
    /// <returns>The configured label.</returns>
    private static Label CreateSummaryLabel()
    {
        var label = new Label { FontAttributes = FontAttributes.Bold };
        label.SetDynamicResource(Label.TextColorProperty, "CrissCrossTextColor");
        return label;
    }

    /// <summary>Creates the native MAUI layout.</summary>
    /// <returns>The composed view.</returns>
    private VerticalStackLayout CreateLayout()
    {
        var root = new VerticalStackLayout { Spacing = LayoutSpacing };
        var startRow = new HorizontalStackLayout { Spacing = LayoutSpacing };
        var endRow = new HorizontalStackLayout { Spacing = LayoutSpacing };
        startRow.Children.Add(_startDatePicker);
        startRow.Children.Add(_startTimePicker);
        endRow.Children.Add(_endDatePicker);
        endRow.Children.Add(_endTimePicker);
        root.Children.Add(_summaryLabel);
        root.Children.Add(startRow);
        root.Children.Add(endRow);
        root.Children.Add(_applyButton);
        return root;
    }

    /// <summary>Projects the current range into the native date/time inputs.</summary>
    /// <param name="range">The range to project.</param>
    private void ApplyRange(DateTimeRange? range)
    {
        _state = _state with { IsApplyingState = true };
        try
        {
            _startDatePicker.Date = range?.Start?.Date;
            _startTimePicker.Time = range?.Start?.TimeOfDay;
            _endDatePicker.Date = range?.End?.Date;
            _endTimePicker.Time = range?.End?.TimeOfDay;
        }
        finally
        {
            _state = _state with { IsApplyingState = false };
        }

        UpdateValidation(range ?? CreateRangeFromInputs());
    }

    /// <summary>Creates a shared range snapshot from the current native inputs.</summary>
    /// <returns>The draft range.</returns>
    private DateTimeRange CreateRangeFromInputs()
    {
        var existingRange = Range;
        var start = CreateEndpoint(_startDatePicker.Date, _startTimePicker.Time, existingRange?.Start?.Offset, TimeZoneInfo.Local);
        var end = CreateEndpoint(_endDatePicker.Date, _endTimePicker.Time, existingRange?.End?.Offset, TimeZoneInfo.Local);
        return existingRange is null ? new(start, end) : new(
            start,
            end,
            existingRange.Preset,
            existingRange.Label,
            existingRange.IsEndInclusive,
            existingRange.MaximumDuration);
    }

    /// <summary>Updates validation and apply affordance for a draft range.</summary>
    /// <param name="range">The draft range.</param>
    private void UpdateValidation(DateTimeRange range)
    {
        _state = _state with { Draft = range };
        _summaryLabel.Text = range.IsValid ? range.DisplayText : range.ValidationMessage;
        _applyButton.CommandParameter = range;
        _applyCommand.ChangeCanExecute();
        _applyButton.IsEnabled = CanApplyCurrentRange();
    }

    /// <summary>Shows a new range, unless it was just built from the inputs.</summary>
    /// <param name="range">The new range.</param>
    private void OnRangeChanged(DateTimeRange? range)
    {
        if (_state.IsStoringInputs)
        {
            UpdateValidation(range!);
            return;
        }

        ApplyRange(range);
    }

    /// <summary>Observes the availability of a new command, without the command keeping this control in memory.</summary>
    /// <param name="oldCommand">The previous command value.</param>
    /// <param name="newCommand">The new command value.</param>
    private void OnApplyRangeCommandChanged(ICommand? oldCommand, ICommand? newCommand)
    {
        StopListening(oldCommand);
        if (!_state.IsUnloaded)
        {
            Listen(newCommand);
        }

        UpdateValidation(CreateRangeFromInputs());
    }

    /// <summary>Follows the availability of a command.</summary>
    /// <param name="command">The command, or <see langword="null"/>.</param>
    private void Listen(ICommand? command)
    {
        if (command is null)
        {
            return;
        }

        var handler = CreateWeakHandler(
            new WeakReference<DateTimeRangePicker>(this),
            static picker => picker.UpdateValidation(picker.CreateRangeFromInputs()));
        _state = _state with { ApplyHandler = handler };
        command.CanExecuteChanged += handler;
    }

    /// <summary>Removes this control's handler from a command.</summary>
    /// <param name="command">The command, or <see langword="null"/>.</param>
    private void StopListening(ICommand? command)
    {
        if (command is null)
        {
            return;
        }

        command.CanExecuteChanged -= _state.ApplyHandler;
        _state = _state with { ApplyHandler = null };
    }

    /// <summary>Follows the command again after the control was unloaded.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event arguments.</param>
    private void OnControlLoaded(object? sender, EventArgs e)
    {
        if (!_state.IsUnloaded)
        {
            return;
        }

        _state = _state with { IsUnloaded = false };
        Listen(ApplyRangeCommand);
        UpdateValidation(CreateRangeFromInputs());
    }

    /// <summary>Leaves nothing behind on the command while the control is unloaded.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event arguments.</param>
    private void OnControlUnloaded(object? sender, EventArgs e)
    {
        _state = _state with { IsUnloaded = true };
        StopListening(ApplyRangeCommand);
    }

    /// <summary>Updates validation after a date input changes.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The date change arguments.</param>
    private void OnDraftChanged(object? sender, DateChangedEventArgs e)
    {
        _ = sender;
        _ = e;
        if (_state.IsApplyingState)
        {
            return;
        }

        UpdateValidation(CreateRangeFromInputs());
    }

    /// <summary>Updates validation after a time input changes.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The property change arguments.</param>
    private void OnTimePickerPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        _ = sender;
        if (_state.IsApplyingState || e.PropertyName != nameof(TimePicker.Time))
        {
            return;
        }

        UpdateValidation(CreateRangeFromInputs());
    }

    /// <summary>Applies a valid draft from the native button.</summary>
    private void ExecuteCurrentRange() => _ = ApplyCurrentRange();

    /// <summary>Checks whether the current draft can be applied.</summary>
    /// <returns>Whether the external command accepts the valid draft.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool CanApplyCurrentRange() => _state.Draft is { IsValid: true } range && ApplyRangeCommand?.CanExecute(range) == true;
}
