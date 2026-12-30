// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a time as a button that opens a list of hours and minutes.</summary>
[TemplatePart(Name = HourPart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = MinutePart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = PeriodPart, Type = typeof(NativeTextBlock))]
[TemplateVisualState(Name = NormalState, GroupName = "CommonStates")]
[TemplateVisualState(Name = PointerOverState, GroupName = "CommonStates")]
[TemplateVisualState(Name = PressedState, GroupName = "CommonStates")]
[TemplateVisualState(Name = DisabledState, GroupName = "CommonStates")]
[TemplateVisualState(Name = "Clock12", GroupName = "ClockStates")]
[TemplateVisualState(Name = "Clock24", GroupName = "ClockStates")]
[TemplateVisualState(Name = "HeaderVisible", GroupName = "HeaderStates")]
[TemplateVisualState(Name = "HeaderHidden", GroupName = "HeaderStates")]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class TimePicker : ButtonBase
{
    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(TimePicker),
        new(null, static (d, _) => ((TimePicker)d).UpdateHeaderState()));

    /// <summary>Property for <see cref="Time"/>.</summary>
    public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
        nameof(Time),
        typeof(TimeSpan),
        typeof(TimePicker),
        new(TimeSpan.Zero, static (d, e) => ((TimePicker)d).SelectedTime = (TimeSpan)e.NewValue));

    /// <summary>Property for <see cref="SelectedTime"/>.</summary>
    public static readonly DependencyProperty SelectedTimeProperty = DependencyProperty.Register(
        nameof(SelectedTime),
        typeof(TimeSpan?),
        typeof(TimePicker),
        new(null, static (d, e) => ((TimePicker)d).OnSelectedTimeChanged((TimeSpan?)e.NewValue)));

    /// <summary>Property for <see cref="ClockIdentifier"/>.</summary>
    public static readonly DependencyProperty ClockIdentifierProperty = DependencyProperty.Register(
        nameof(ClockIdentifier),
        typeof(ClockIdentifier),
        typeof(TimePicker),
        new(ClockIdentifier.Clock24Hour, static (d, _) => ((TimePicker)d).UpdateClock()));

    /// <summary>The name of the hour text in the template.</summary>
    private const string HourPart = "PART_Hour";

    /// <summary>The name of the minute text in the template.</summary>
    private const string MinutePart = "PART_Minute";

    /// <summary>The name of the AM or PM text in the template.</summary>
    private const string PeriodPart = "PART_Period";

    /// <summary>The resting state.</summary>
    private const string NormalState = "Normal";

    /// <summary>The state below the pointer.</summary>
    private const string PointerOverState = "PointerOver";

    /// <summary>The state while the button is down.</summary>
    private const string PressedState = "Pressed";

    /// <summary>The state that does not accept input.</summary>
    private const string DisabledState = "Disabled";

    /// <summary>The hours in half a day.</summary>
    private const int HoursInPeriod = 12;

    /// <summary>The largest step between minutes.</summary>
    private const int MaximumIncrement = 59;

    /// <summary>The values that change.</summary>
    private TimePickerState _state;

    /// <summary>Initializes a new instance of the <see cref="TimePicker"/> class.</summary>
    public TimePicker()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(TimePicker));
        Click += OnPickerClicked;
        IsEnabledChanged += static (sender, _) => ((TimePicker)sender).UpdateCommonState();
        DependencyPropertyChangedCallback pointerChanged = OnPointerStateChanged;
        _ = RegisterPropertyChangedCallback(IsPressedProperty, pointerChanged);
        _ = RegisterPropertyChangedCallback(IsPointerOverProperty, pointerChanged);
    }

    /// <summary>Gets the list of hours and minutes, or <see langword="null"/> before it first opens.</summary>
    internal TimePickerFlyout? Flyout => _state.Flyout;

    /// <summary>Formats a time for the three columns of the button.</summary>
    /// <param name="time">The time, or <see langword="null"/> when nothing is selected.</param>
    /// <param name="clock">The clock system.</param>
    /// <returns>The hour, the minute and the half of the day. Without a time, these are the names of the columns.</returns>
    internal static TimeText Format(TimeSpan? time, ClockIdentifier clock)
    {
        if (time is not { } value)
        {
            return new("hour", "minute", "AM");
        }

        var minute = value.Minutes.ToString("00", CultureInfo.CurrentCulture);
        var period = value.Hours < HoursInPeriod ? "AM" : "PM";
        if (clock == ClockIdentifier.Clock24Hour)
        {
            return new(value.Hours.ToString(CultureInfo.CurrentCulture), minute, period);
        }

        var hour = value.Hours % HoursInPeriod;
        return new((hour == 0 ? HoursInPeriod : hour).ToString(CultureInfo.CurrentCulture), minute, period);
    }

    /// <summary>Gets the name that the system uses for a clock.</summary>
    /// <param name="clock">The clock system.</param>
    /// <returns>The system name.</returns>
    internal static string GetSystemClock(ClockIdentifier clock) =>
        clock == ClockIdentifier.Clock12Hour ? "12HourClock" : "24HourClock";

    /// <summary>Limits the step between minutes to what the list can show.</summary>
    /// <param name="increment">The requested step.</param>
    /// <returns>A step from 1 to 59.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int LimitIncrement(int increment) => Math.Clamp(increment, 1, MaximumIncrement);

    /// <summary>Chooses the visual state of the button.</summary>
    /// <param name="isEnabled">Whether the button accepts input.</param>
    /// <param name="isPressed">Whether the button is down.</param>
    /// <param name="isPointerOver">Whether the pointer is over the button.</param>
    /// <returns>The name of the state.</returns>
    internal static string GetCommonState(bool isEnabled, bool isPressed, bool isPointerOver)
    {
        if (!isEnabled)
        {
            return DisabledState;
        }

        if (isPressed)
        {
            return PressedState;
        }

        return isPointerOver ? PointerOverState : NormalState;
    }

    /// <summary>Opens the list of hours and minutes at the current time.</summary>
    internal void OpenFlyout()
    {
        if (_state.Flyout is null)
        {
            TimePickerFlyout? flyout = new() { Placement = FlyoutPlacementMode.Bottom };
            _state = _state with { Flyout = flyout };
            _state.Flyout.TimePicked += (_, args) => SelectedTime = args.NewTime;
        }

        _state.Flyout.ClockIdentifier = GetSystemClock(ClockIdentifier);
        _state.Flyout.MinuteIncrement = LimitIncrement(MinuteIncrement);
        _state.Flyout.Time = Time;
        _state.Flyout.ShowAt(this);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with
        {
            Hour = GetTemplateChild(HourPart) as NativeTextBlock,
            Minute = GetTemplateChild(MinutePart) as NativeTextBlock,
            Period = GetTemplateChild(PeriodPart) as NativeTextBlock,
        };
        UpdateClock();
        UpdateHeaderState();
        UpdateCommonState();
    }

    /// <summary>Follows a pointer that moves over or presses the button.</summary>
    /// <param name="d">The picker.</param>
    /// <param name="property">The pointer property. The callback does not use it.</param>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPointerStateChanged(DependencyObject d, DependencyProperty property) => ((TimePicker)d).UpdateCommonState();

    /// <summary>Copies a new selection to <see cref="Time"/> and shows it.</summary>
    /// <param name="time">The new selection.</param>
    private void OnSelectedTimeChanged(TimeSpan? time)
    {
        if (time is { } value)
        {
            Time = value;
        }

        UpdateText();
    }

    /// <summary>Opens the list when the button is clicked.</summary>
    /// <param name="sender">The picker.</param>
    /// <param name="e">The click data. The handler does not use it.</param>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPickerClicked(object sender, RoutedEventArgs e) => OpenFlyout();

    /// <summary>Shows the current time in the template.</summary>
    private void UpdateText()
    {
        var (hour, minute, period) = Format(SelectedTime, ClockIdentifier);
        _state.Hour?.Text = hour;
        _state.Minute?.Text = minute;
        _state.Period?.Text = period;
    }

    /// <summary>Shows the columns and the hours of the current clock.</summary>
    private void UpdateClock()
    {
        UpdateText();
        _ = VisualStateManager.GoToState(this, ClockIdentifier == ClockIdentifier.Clock12Hour ? "Clock12" : "Clock24", false);
    }

    /// <summary>Shows the header only when there is one.</summary>
    private void UpdateHeaderState() =>
        _ = VisualStateManager.GoToState(this, Header is null ? "HeaderHidden" : "HeaderVisible", false);

    /// <summary>Shows how the pointer interacts with the button.</summary>
    private void UpdateCommonState() =>
        _ = VisualStateManager.GoToState(this, GetCommonState(IsEnabled, IsPressed, IsPointerOver), true);
}
