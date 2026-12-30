// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Windows.Threading;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using DoubleReplaySignal =
    ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<CrissCross.Reactive.WPF.UI.Controls.NumberPadReading<double>>;
using FloatReplaySignal =
    ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<CrissCross.Reactive.WPF.UI.Controls.NumberPadReading<float>>;
#else
using DoubleReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<CrissCross.WPF.UI.Controls.NumberPadReading<double>>;
using FloatReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<CrissCross.WPF.UI.Controls.NumberPadReading<float>>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Numeric Push Button.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class NumericPushButton : System.Windows.Controls.Button, INumberPadButton, IDisposable
{
    /// <summary>Defaults decimal points.</summary>
    public static readonly DependencyProperty DecimalPlacesProperty = DependencyProperty.Register(
        nameof(DecimalPlaces),
        typeof(int),
        typeof(NumericPushButton),
        new UIPropertyMetadata(0, UpdateDecimalPlaces));

    /// <summary>The error visible property.</summary>
    public static readonly DependencyProperty ErrorVisibleProperty = DependencyProperty.Register(
        nameof(ErrorVisible),
        typeof(Visibility),
        typeof(NumericPushButton),
        new(Visibility.Hidden, static (d, _) => ((NumericPushButton)d).RestartErrorTimer()));

    /// <summary>The mask color property.</summary>
    public static readonly DependencyProperty MaskColorProperty = DependencyProperty.Register(
        nameof(MaskColor),
        typeof(Brush),
        typeof(NumericPushButton),
        new(Brushes.Black, UpdateMask));

    /// <summary>Maximum of the size of value.</summary>
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double?),
        typeof(NumericPushButton),
        new UIPropertyMetadata(double.MaxValue, MaximumChanged));

    /// <summary>Minimum size of value.</summary>
    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum),
        typeof(double?),
        typeof(NumericPushButton),
        new UIPropertyMetadata(double.MinValue, MinimumChanged));

    /// <summary>The units on new line property.</summary>
    public static readonly DependencyProperty UnitsOnNewLineProperty = DependencyProperty.Register(
        nameof(UnitsOnNewLine),
        typeof(bool),
        typeof(NumericPushButton),
        new(false, UpdateNewLine));

    /// <summary>The units on new line property.</summary>
    public static readonly DependencyProperty UseSeperateEditValueProperty = DependencyProperty.Register(
        nameof(UseSeperateEditValue),
        typeof(bool),
        typeof(NumericPushButton),
        new(false, UpdateValue));

    /// <summary>Units Dependency Property.</summary>
    public static readonly DependencyProperty UnitsProperty = DependencyProperty.Register(
        nameof(Units),
        typeof(string),
        typeof(NumericPushButton),
        new("Units", UnitsChanged));

    /// <summary>Value Change.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(NumericPushButton),
        new(0D, UpdateValue));

    /// <summary>Edited Value Change.</summary>
    public static readonly DependencyProperty EditedValueProperty = DependencyProperty.Register(
        nameof(EditedValue),
        typeof(double),
        typeof(NumericPushButton),
        new(0D, UpdateValue));

    /// <summary>The use criss cross theme manager property.</summary>
    public static readonly DependencyProperty UseCrissCrossThemeManagerProperty = DependencyProperty.Register(
        nameof(UseCrissCrossThemeManager),
        typeof(bool),
        typeof(NumericPushButton),
        new(true, UpdateUseCrissCross));

    /// <summary>The coercion of <see cref="UIElement.IsEnabled"/> that a button has without a keypad.</summary>
    private static readonly CoerceValueCallback InheritedIsEnabled =
        IsEnabledProperty.GetMetadata(typeof(System.Windows.Controls.Button)).CoerceValueCallback;

    /// <summary>Owns subscriptions that end when the button is disposed.</summary>
    private readonly CompositeDisposable _keypadDisposable = [];

    /// <summary>The values that change while the instance is in use.</summary>
    private NumericPushButtonState _state = new() { ErrrorTimer = null!, IsEnabledFalseTimer = null! };

    /// <summary>Initializes static members of the <see cref="NumericPushButton"/> class.</summary>
    static NumericPushButton() =>
        IsEnabledProperty.OverrideMetadata(typeof(NumericPushButton), new FrameworkPropertyMetadata { CoerceValueCallback = CoerceKeypadEnabled });

    /// <summary>Initializes a new instance of the <see cref="NumericPushButton"/> class.</summary>
    public NumericPushButton() => DefaultStyleKey = typeof(NumericPushButton);

    /// <summary>Gets a value indicating whether the button is waiting to close its keypad.</summary>
    internal bool IsClosingKeypad => _state.IsEnabledFalseTimer.IsEnabled;

    /// <summary>Gets a value indicating whether this instance is in design mode.</summary>
    /// <value>
    ///   <c>true</c> if this instance is in design mode; otherwise, <c>false</c>.
    /// </value>
    protected bool InDesignMode => DesignerProperties.GetIsInDesignMode(this);

    /// <summary>Disposes the keypad.</summary>
    public void DisposeKeypad()
    {
        _state.Keypad?.Dispose();
        _state = _state with { Keypad = null };
        _state.IsEnabledFalseTimer?.Stop();
        HoldForKeypad(false);
    }

    /// <summary>Decides whether a value may be kept.</summary>
    /// <param name="value">The value being set.</param>
    /// <param name="minimum">The lower limit, or null for none.</param>
    /// <param name="maximum">The upper limit, or null for none.</param>
    /// <returns>True when the value is a number inside the limits.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsWithinLimits(double value, double? minimum, double? maximum) =>
        CrissCross.ControlRules.NumberLimits.IsWithin(value, minimum, maximum);

    /// <summary>Disposes the specified disposing.</summary>
    /// <param name="disposing">if set to <c>true</c> [disposing].</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        _state.ErrrorTimer?.Stop();
        _state.IsEnabledFalseTimer?.Stop();
        _valueD.Dispose();
        _valueF.Dispose();
        DisposeKeypad();
        _keypadDisposable.Dispose();
    }

    /// <summary>Maximum Changed Dependency.</summary>
    /// <param name="d">Dependency Object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void MaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var sb = (NumericPushButton)d;
        if (e.NewValue is not double max)
        {
            return;
        }

        var keypad = sb._state.Keypad;
        if (keypad is not null)
        {
            keypad.Value.Maximum = max;
        }

        if (sb.Value <= max)
        {
            return;
        }

        sb.SetCurrentValue(ValueProperty, max);
        if (keypad is not null)
        {
            keypad.Value.Value = max;
        }
    }

    /// <summary>The minimum Changed.</summary>
    /// <param name="d">Dependency Object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void MinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var sb = (NumericPushButton)d;
        if (e.NewValue is not double minVal)
        {
            return;
        }

        var keypad = sb._state.Keypad;
        if (keypad is not null)
        {
            keypad.Value.Minimum = minVal;
        }

        if (sb.Value >= minVal)
        {
            return;
        }

        sb.SetCurrentValue(ValueProperty, minVal);
        if (keypad is not null)
        {
            keypad.Value.Value = minVal;
        }
    }

    /// <summary>Change the units displayed.</summary>
    /// <param name="d">Dependency Object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void UnitsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var sb = (NumericPushButton)d;

        if (sb._state.Keypad is not null)
        {
            sb._state.Keypad.Unit.Content = e.NewValue.ToString();
        }

        _ = sb.UpdateSpinButtonContent();
    }

    /// <summary>Update the decimals.</summary>
    /// <param name="d">the dependency object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void UpdateDecimalPlaces(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var sb = (NumericPushButton)d;

        if (sb._state.Keypad is NumberPad keypad)
        {
            keypad.Value.MaxDecimalPlaces = (int)e.NewValue;
        }

        _ = sb.UpdateSpinButtonContent();
    }

    /// <summary>Updates the mask.</summary>
    /// <param name="d">The dependency object.</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
    private static void UpdateMask(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var c = (NumericPushButton)d;
        if (c._state.Keypad is not NumberPad keypad)
        {
            return;
        }

        c.MaskColor = (Brush)e.NewValue;
        keypad.MaskColor = c.MaskColor;
    }

    /// <summary>Updates the new line.</summary>
    /// <param name="d">The dependency object.</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
    private static void UpdateNewLine(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        _ = ((NumericPushButton)d).UpdateSpinButtonContent();

    /// <summary>Updates the use criss cross.</summary>
    /// <param name="d">The d.</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
    private static void UpdateUseCrissCross(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var c = (NumericPushButton)d;
        if (c._state.Keypad is not NumberPad keypad)
        {
            return;
        }

        c.UseCrissCrossThemeManager = (bool)e.NewValue;
        keypad.UseCrissCrossThemeManager = c.UseCrissCrossThemeManager;
    }

    /// <summary>Updates the Value that was changed.</summary>
    /// <param name="d">the dependency object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void UpdateValue(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (
            e.NewValue is not double newdbl
            || e.OldValue is not double olddbl
            || DoubleComparison.AreClose(newdbl, olddbl)
            || d is not NumericPushButton sb)
        {
            return;
        }

        // Putting a rejected value back raises this callback again, which must neither publish nor reject.
        if (sb._state.RestoringValue)
        {
            return;
        }

        if (IsWithinLimits(newdbl, sb.Minimum, sb.Maximum))
        {
            sb.UpdateText();
            return;
        }

        sb._state = sb._state with { RestoringValue = true };
        sb.SetCurrentValue(e.Property, olddbl);
        sb._state = sb._state with { RestoringValue = false };
    }

    /// <summary>Starts the delay that hides the error again, each time the error is shown.</summary>
    private void RestartErrorTimer()
    {
        // The timers are made during construction, after which a style or a caller may show the error.
        _state.ErrrorTimer?.Stop();
        if (ErrorVisible == Visibility.Visible)
        {
            _state.ErrrorTimer?.Start();
        }
    }

    /// <summary>Update the text of button.</summary>
    private void UpdateText()
    {
        _ = this.UpdateSpinButtonContent();
        NumberPadReading<double> v = new(UserChanged, Value);
        if (_valueD.HasObservers)
        {
            _valueD.OnNext(v);
        }

        if (_valueF.HasObservers)
        {
            _valueF.OnNext(new(UserChanged, (float)Value));
        }

        ValueChanged?.Invoke(this, new NumberPadValueChangedEventArgs(UserChanged, Value));
        UserChanged = false;
    }
}
