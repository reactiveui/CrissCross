// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Data;
using System.Windows.Input;
using CrissCross.ControlRules;

using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays and edits a number using a culture-aware formatter and optional step buttons.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(NumberBox), "NumberBox.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public partial class NumberBox : System.Windows.Controls.TextBox, ITextInputHost
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double?),
        typeof(NumberBox),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            static (d, e) => OnValuePropertyChanged((NumberBox)d, (double?)e.OldValue),
            null,
            false,
            UpdateSourceTrigger.PropertyChanged));

    /// <summary>Property for <see cref="MaxDecimalPlaces"/>.</summary>
    public static readonly DependencyProperty MaxDecimalPlacesProperty = DependencyProperty.Register(
        nameof(MaxDecimalPlaces),
        typeof(int),
        typeof(NumberBox),
        new(6));

    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(NumberBox),
        new(1.0D));

    /// <summary>Property for <see cref="LargeChange"/>.</summary>
    public static readonly DependencyProperty LargeChangeProperty = DependencyProperty.Register(
        nameof(LargeChange),
        typeof(double),
        typeof(NumberBox),
        new(10.0D));

    /// <summary>Property for <see cref="SpinButtonPlacementMode"/>.</summary>
    public static readonly DependencyProperty SpinButtonPlacementModeProperty = DependencyProperty.Register(
        nameof(SpinButtonPlacementMode),
        typeof(NumberBoxSpinButtonPlacementMode),
        typeof(NumberBox),
        new(NumberBoxSpinButtonPlacementMode.Inline));

    /// <summary>Property for <see cref="NumberFormatter"/>.</summary>
    public static readonly DependencyProperty NumberFormatterProperty = DependencyProperty.Register(
        nameof(NumberFormatter),
        typeof(INumberFormatter),
        typeof(NumberBox),
        new(null, static (_, e) => OnNumberFormatterPropertyChanged(e.NewValue)));

    /// <summary>Routed event for <see cref="ValueChanged"/>.</summary>
    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ValueChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(NumberBox));

    /// <summary>Prevents a nested value change from repeating the range and display updates.</summary>
    private int _valueUpdating;

    /// <summary>Initializes static members of the <see cref="NumberBox"/> class.</summary>
    /// <remarks>Sets the default input to a single line.</remarks>
    static NumberBox()
    {
        AcceptsReturnProperty.OverrideMetadata(typeof(NumberBox), new FrameworkPropertyMetadata(false));
        MaxLinesProperty.OverrideMetadata(typeof(NumberBox), new FrameworkPropertyMetadata(1));
        MinLinesProperty.OverrideMetadata(typeof(NumberBox), new FrameworkPropertyMetadata(1));
        EventManager.RegisterClassHandler(
            typeof(NumberBox),
            DataObject.PastingEvent,
            new DataObjectPastingEventHandler(OnPasting));
    }

    /// <summary>Initializes a new instance of the <see cref="NumberBox"/> class.</summary>
    public NumberBox()
    {
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(OnTemplateButtonClick));
        CurrentPlaceholderEnabled = PlaceholderEnabled;
        NumberFormatter ??= GetRegionalSettingsAwareDecimalFormatter();
    }

    /// <summary>Occurs when the value changes, including when a user commits input or code assigns a different value.</summary>
    public event EventHandler<RoutedEventArgs> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);

        if (IsReadOnly)
        {
            return;
        }

        _ = HandleKeyUp(e.Key);
    }

    /// <summary>Runs when a button of the template is clicked.</summary>
    /// <param name="parameter">The button.</param>
    protected virtual void OnTemplateButtonClick(string? parameter)
    {
#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO: {typeof(NumberBox)} button clicked with param: {parameter}",
            "CrissCross.WPF.UI.NumberBox");
#endif

        if (parameter is "clear")
        {
            OnClearButtonClick();
        }
        else if (parameter is "increment")
        {
            StepValue(SmallChange);
        }
        else if (parameter is "decrement")
        {
            StepValue(-SmallChange);
        }

        // NOTE: Focus looks and works well with mouse and Clear button. But it sucks for spin buttons
        _ = Focus();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        HideClearButton();
        ValidateInput();
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(
        System.Windows.Controls.ControlTemplate oldTemplate,
        System.Windows.Controls.ControlTemplate newTemplate)
    {
        base.OnTemplateChanged(oldTemplate, newTemplate);

        // If Text has been set, but Value hasn't, update Value based on Text.
        if (!string.IsNullOrEmpty(Text) && Value is null)
        {
            UpdateValueToText();
        }
        else
        {
            UpdateTextToValue();
        }
    }

    /// <summary>Is called when <see cref="Value" /> in this <see cref="NumberBox" /> changes.</summary>
    /// <param name="d">The d.</param>
    /// <param name="oldValue">The previous value, or null if the box had no number.</param>
    protected virtual void OnValueChanged(DependencyObject d, double? oldValue)
    {
        if (Interlocked.Exchange(ref _valueUpdating, 1) != 0)
        {
            return;
        }

        // A handler or formatter that throws must not leave the box ignoring every later value.
        try
        {
            var newValue = Value;

            var limited = NumberLimits.Limit(newValue, Minimum, Maximum);
            if (!Nullable.Equals(limited, newValue))
            {
                SetCurrentValue(ValueProperty, limited);
            }

            if (!Nullable.Equals(newValue, oldValue))
            {
                RaiseEvent(new(ValueChangedEvent));
            }

            UpdateTextToValue();
        }
        finally
        {
            Volatile.Write(ref _valueUpdating, 0);
        }
    }

    /// <summary>Is called when something is about to be pasted into this <see cref="NumberBox" />.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="DataObjectPastingEventArgs"/> instance containing the event data.</param>
    protected virtual void OnClipboardPaste(object sender, DataObjectPastingEventArgs e)
    {
        // The text does not hold the pasted data yet. Checking it now could rewrite a half-typed number and move
        // the caret, so a paste is checked when focus leaves, like typed text.
        if (sender is not NumberBox || _state.IsPasting)
        {
            return;
        }

        ValidateInput();
    }

    /// <summary>Passes a paste to the overridable method of the box.</summary>
    /// <param name="sender">The box.</param>
    /// <param name="e">The data about to be pasted.</param>
    private static void OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        var box = (NumberBox)sender;
        box._state = box._state with { IsPasting = true };
        try
        {
            box.OnClipboardPaste(box, e);
        }
        finally
        {
            box._state = box._state with { IsPasting = false };
        }
    }

    /// <summary>Forwards a value change to the box so it can validate and update its text.</summary>
    /// <param name="numberBox">The box whose numeric value changed.</param>
    /// <param name="oldValue">The former value, or null if the box had no number.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnValuePropertyChanged(NumberBox numberBox, double? oldValue) => numberBox.OnValueChanged(numberBox, oldValue);

    /// <summary>Checks that the changed formatter can also parse user input.</summary>
    /// <param name="newValue">The formatter assigned to the number box.</param>
    /// <exception cref="ArgumentException">The formatter does not implement <see cref="INumberParser"/>.</exception>
    private static void OnNumberFormatterPropertyChanged(object newValue)
    {
        if (newValue is INumberParser)
        {
            return;
        }

        throw new ArgumentException(
            $"{nameof(NumberFormatter)} must implement {typeof(INumberParser)}",
            nameof(NumberFormatter));
    }

    /// <summary>Handles keyboard shortcuts for value stepping and validation.</summary>
    /// <param name="key">The released key.</param>
    /// <returns><see langword="true"/> when the key was handled.</returns>
    private bool HandleKeyUp(Key key) =>
        key switch
        {
            Key.PageUp => StepValueAndReturnTrue(LargeChange),
            Key.PageDown => StepValueAndReturnTrue(-LargeChange),
            Key.Up => StepValueAndReturnTrue(SmallChange),
            Key.Down => StepValueAndReturnTrue(-SmallChange),
            Key.Enter => ValidateInputAndReturnHandled(),
            _ => false,
        };

    /// <summary>Steps the value and reports the key as handled.</summary>
    /// <param name="change">The value change.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool StepValueAndReturnTrue(double change)
    {
        StepValue(change);
        return true;
    }

    /// <summary>Validates editable text when enter commits input.</summary>
    /// <returns><see langword="true"/> when enter committed input.</returns>
    private bool ValidateInputAndReturnHandled()
    {
        if (TextWrapping == TextWrapping.Wrap)
        {
            return false;
        }

        ValidateInput();
        MoveCaretToTextEnd();
        return true;
    }

    /// <summary>Commits the typed text before stepping the value, then moves the caret to the end.</summary>
    /// <param name="change">The signed amount to add. The step starts from zero when the box is empty.</param>
    private void StepValue(double change)
    {
#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO: {typeof(NumberBox)} {nameof(StepValue)} raised, change {change}",
            "CrissCross.WPF.UI.NumberBox");
#endif

        // Before adjusting the value, validate the contents of the textbox so we don't override it.
        ValidateInput();

        var newValue = Value ?? 0;

        newValue += change;

        SetCurrentValue(ValueProperty, newValue);

        MoveCaretToTextEnd();
    }

    /// <summary>Displays the value rounded to the configured decimal places, or clears the text if the value is null.</summary>
    private void UpdateTextToValue()
    {
        // text = value
        var newText = string.Empty;

        if (Value is not null)
        {
            newText = NumberFormatter.FormatDouble(NumberLimits.Round((double)Value, MaxDecimalPlaces));
        }

        SetCurrentValue(TextProperty, newText);
    }

    /// <summary>Parses and validates the edited text before updating the numeric value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateValueToText() => ValidateInput();

    /// <summary>Clears the value for blank input, clamps parsed numbers to range and restores the display if parsing returns null.</summary>
    private void ValidateInput()
    {
        var text = Text.Trim();

        if (string.IsNullOrEmpty(text))
        {
            SetCurrentValue(ValueProperty, null);

            return;
        }

        var numberParser = NumberFormatter as INumberParser;
        var value = numberParser!.ParseDouble(text);

        // "NaN" parses, but no bound can hold it, so it is treated as text that is not a number.
        if (value is null || double.IsNaN(value.Value) || Nullable.Equals(Value, value))
        {
            UpdateTextToValue();

            return;
        }

        SetCurrentValue(ValueProperty, NumberLimits.Limit(value, Minimum, Maximum));

        UpdateTextToValue();
    }

    /// <summary>Places the caret after the last character of the displayed text.</summary>
    private void MoveCaretToTextEnd() => CaretIndex = Text.Length;
}
