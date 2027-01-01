// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays and edits a number using a culture-aware formatter and optional step buttons.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "SpinButtonStates", Name = NumberBoxInput.SpinButtonsCollapsed)]
[TemplateVisualState(GroupName = "SpinButtonStates", Name = NumberBoxInput.SpinButtonsCompact)]
[TemplateVisualState(GroupName = "SpinButtonStates", Name = NumberBoxInput.SpinButtonsInline)]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class NumberBox : Microsoft.UI.Xaml.Controls.TextBox, ITextInputHost
{
    /// <summary>Identifies the <see cref="Value"/> dependency property.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double?),
        typeof(NumberBox),
        new(null, static (d, e) => ((NumberBox)d).OnValueChanged(d, (double?)e.OldValue)));

    /// <summary>Identifies the <see cref="MaxDecimalPlaces"/> dependency property.</summary>
    public static readonly DependencyProperty MaxDecimalPlacesProperty = DependencyProperty.Register(
        nameof(MaxDecimalPlaces),
        typeof(int),
        typeof(NumberBox),
        new(DefaultDecimalPlaces, static (d, _) => ((NumberBox)d).UpdateTextToValue()));

    /// <summary>Identifies the <see cref="SmallChange"/> dependency property.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(NumberBox),
        new(1D));

    /// <summary>Identifies the <see cref="LargeChange"/> dependency property.</summary>
    public static readonly DependencyProperty LargeChangeProperty = DependencyProperty.Register(
        nameof(LargeChange),
        typeof(double),
        typeof(NumberBox),
        new(10D));

    /// <summary>Identifies the <see cref="SpinButtonPlacementMode"/> dependency property.</summary>
    public static readonly DependencyProperty SpinButtonPlacementModeProperty = DependencyProperty.Register(
        nameof(SpinButtonPlacementMode),
        typeof(NumberBoxSpinButtonPlacementMode),
        typeof(NumberBox),
        new(NumberBoxSpinButtonPlacementMode.Inline, static (d, _) => ((NumberBox)d).UpdateSpinButtonState()));

    /// <summary>Identifies the <see cref="NumberFormatter"/> dependency property.</summary>
    public static readonly DependencyProperty NumberFormatterProperty = DependencyProperty.Register(
        nameof(NumberFormatter),
        typeof(INumberFormatter),
        typeof(NumberBox),
        new(null, static (d, e) => ((NumberBox)d).OnNumberFormatterChanged(e.NewValue)));

    /// <summary>The default number of decimal places.</summary>
    private const int DefaultDecimalPlaces = 6;

    /// <summary>One while a value change is in progress, so that the limits do not start another one.</summary>
    private int _isUpdatingValue;

    /// <summary>Initializes a new instance of the <see cref="NumberBox"/> class.</summary>
    public NumberBox()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(NumberBox));
        InitializeTextInput();
        NumberFormatter = GetRegionalSettingsAwareDecimalFormatter();
        Paste += OnClipboardPaste;
        IsEnabledChanged += static (sender, _) => ((NumberBox)sender).UpdateSpinButtonState();
        _ = RegisterPropertyChangedCallback(IsReadOnlyProperty, static (d, _) => ((NumberBox)d).UpdateSpinButtonState());
    }

    /// <summary>Occurs when the value changes, including when a user commits input or code assigns a different value.</summary>
    public event EventHandler<RoutedEventArgs>? ValueChanged;

    /// <summary>Checks whether a paste puts its text in the box.</summary>
    /// <param name="isHandled">Whether the paste was cancelled, or <see langword="null"/> without event data.</param>
    /// <returns><see langword="true"/> if the paste goes ahead.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool PasteInserts(bool? isHandled) => isHandled is false;

    /// <summary>Gets how far a key changes the value.</summary>
    /// <param name="key">The released key.</param>
    /// <param name="smallChange">The step of the arrow keys.</param>
    /// <param name="largeChange">The step of the page keys.</param>
    /// <returns>The change, or <see langword="null"/> for a key that does not step.</returns>
    internal static double? GetKeyStep(VirtualKey key, double smallChange, double largeChange) =>
        key switch
        {
            VirtualKey.PageUp => largeChange,
            VirtualKey.PageDown => -largeChange,
            VirtualKey.Up => smallChange,
            VirtualKey.Down => -smallChange,
            _ => null,
        };

    /// <summary>Decides whether a key commits the typed text.</summary>
    /// <param name="key">The released key.</param>
    /// <param name="wrapping">How the box wraps its text.</param>
    /// <returns><see langword="true"/> for Enter in a box that does not wrap.</returns>
    internal static bool IsCommitKey(VirtualKey key, TextWrapping wrapping) =>
        key == VirtualKey.Enter && wrapping != TextWrapping.Wrap;

    /// <summary>Steps the value or commits the typed text for a key, unless the box is read-only.</summary>
    /// <param name="box">The box.</param>
    /// <param name="key">The released key.</param>
    internal static void HandleKey(NumberBox box, VirtualKey key)
    {
        if (box.IsReadOnly)
        {
            return;
        }

        if (GetKeyStep(key, box.SmallChange, box.LargeChange) is { } step)
        {
            box.StepValue(step);
            return;
        }

        if (!IsCommitKey(key, box.TextWrapping))
        {
            return;
        }

        box.ValidateInput();
        box.MoveCaretToTextEnd();
    }

    /// <summary>Notes a paste, so that the next text change checks the pasted text.</summary>
    /// <param name="inserts">Whether the paste puts its text in the box.</param>
    internal void ExpectPaste(bool inserts) => _state = _state with { IsPasting = inserts && !IsReadOnly };

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
        UpdateClearButtonState();
        UpdatePlaceholderState();
        UpdateSpinButtonState();

        // Markup can set only the text. The value then comes from the text.
        if (Value is null && !string.IsNullOrEmpty(Text))
        {
            ValidateInput();
            return;
        }

        UpdateTextToValue();
    }

    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    protected override void OnKeyUp(KeyRoutedEventArgs e)
    {
        base.OnKeyUp(e);

        if (e is null)
        {
            return;
        }

        HandleKey(this, e.Key);
    }

    /// <summary>Runs the action of a template button.</summary>
    /// <param name="parameter">The name of the action.</param>
    protected virtual void OnTemplateButtonClick(string? parameter)
    {
        switch (parameter)
        {
            case "clear":
            {
                OnClearButtonClick();
                break;
            }

            case "increment":
            {
                StepValue(SmallChange);
                break;
            }

            case "decrement":
            {
                StepValue(-SmallChange);
                break;
            }
        }

        _ = Focus(FocusState.Programmatic);
    }

    /// <summary>Updates the box after its text changes.</summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnTextChanged(TextChangedEventArgs e)
    {
        SetPlaceholderTextVisibility();
        RevealClearButton();
        if (!_state.IsPasting)
        {
            return;
        }

        _state = _state with { IsPasting = false };
        ValidateInput();
        MoveCaretToTextEnd();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);
        TextInputs.MoveCaretOnFocus(this);
        RevealClearButton();
        UpdateSpinButtonState();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        HideClearButton();
        ValidateInput();
        UpdateSpinButtonState();
    }

    /// <summary>Is called when <see cref="Value" /> in this <see cref="NumberBox" /> changes.</summary>
    /// <param name="d">The number box.</param>
    /// <param name="oldValue">The previous value, or null if the box had no number.</param>
    protected virtual void OnValueChanged(DependencyObject d, double? oldValue)
    {
        if (Interlocked.Exchange(ref _isUpdatingValue, 1) != 0)
        {
            return;
        }

        try
        {
            var limited = NumberBoxInput.Limit(Value, Minimum, Maximum);
            if (!Nullable.Equals(limited, Value))
            {
                Value = limited;
            }
        }
        finally
        {
            Volatile.Write(ref _isUpdatingValue, 0);
        }

        UpdateTextToValue();
        if (Nullable.Equals(Value, oldValue))
        {
            return;
        }

        ValueChanged?.Invoke(this, new());
    }

    /// <summary>Is called when something is pasted in this <see cref="NumberBox" />. The pasted text is checked after it is in the box.</summary>
    /// <param name="sender">The number box.</param>
    /// <param name="e">The event data. The paste is cancelled if the event is handled.</param>
    [ExcludeFromCodeCoverage]
    protected virtual void OnClipboardPaste(object sender, TextControlPasteEventArgs e) => ExpectPaste(PasteInserts(e?.Handled));

    /// <summary>Checks that the changed formatter can also parse user input, and shows the value with it.</summary>
    /// <param name="newValue">The formatter assigned to the number box.</param>
    /// <exception cref="ArgumentException">The formatter does not implement <see cref="INumberParser"/>.</exception>
    private void OnNumberFormatterChanged(object newValue)
    {
        if (newValue is not INumberParser)
        {
            throw new ArgumentException(
                $"{nameof(NumberFormatter)} must implement {typeof(INumberParser)}",
                nameof(newValue));
        }

        if (Value is null)
        {
            return;
        }

        UpdateTextToValue();
    }

    /// <summary>Commits the typed text before stepping the value, then moves the caret to the end.</summary>
    /// <param name="change">The signed amount to add. The step starts from zero when the box is empty.</param>
    private void StepValue(double change)
    {
        // The step starts from the number that the user typed.
        ValidateInput();

        Value = (Value ?? 0D) + change;

        MoveCaretToTextEnd();
    }

    /// <summary>Displays the value rounded to the configured decimal places, or clears the text if the value is null.</summary>
    private void UpdateTextToValue()
    {
        var text = NumberBoxInput.Format(Value, NumberFormatter, MaxDecimalPlaces);
        if (string.Equals(text, Text, StringComparison.Ordinal))
        {
            return;
        }

        Text = text;
    }

    /// <summary>Turns the edited text into the value, or restores the text if it is not a number.</summary>
    private void ValidateInput()
    {
        var text = Text.Trim();

        if (text.Length == 0)
        {
            Value = null;
            return;
        }

        // The text can be rounded. Reading it back would then lose digits of the value.
        if (Value is not null && string.Equals(text, NumberBoxInput.Format(Value, NumberFormatter, MaxDecimalPlaces), StringComparison.Ordinal))
        {
            return;
        }

        var value = NumberBoxInput.Parse(text, (INumberParser)NumberFormatter, AcceptsExpression, CultureInfo.CurrentCulture);
        if (value is null && ValidationMode == NumberBoxValidationMode.Disabled)
        {
            return;
        }

        if (value is not null)
        {
            Value = NumberBoxInput.Limit(value, Minimum, Maximum);
        }

        UpdateTextToValue();
    }

    /// <summary>Places the caret after the last character of the displayed text.</summary>
    private void MoveCaretToTextEnd() => SelectionStart = Text.Length;

    /// <summary>Shows the step buttons that fit the placement mode and the focus.</summary>
    private void UpdateSpinButtonState() => _ = VisualStateManager.GoToState(
        this,
        NumberBoxInput.GetSpinButtonState(SpinButtonPlacementMode, IsEnabled && !IsReadOnly, HasFocus),
        false);
}
