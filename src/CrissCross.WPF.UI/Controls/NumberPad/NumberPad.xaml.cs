// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Opens a numeric keypad over its owner and applies the owner's input limits.</summary>
public partial class NumberPad : IDisposable
{
    /// <summary>The hide mask property.</summary>
    public static readonly DependencyProperty HideMaskProperty = DependencyProperty.Register(
        nameof(HideMask),
        typeof(bool),
        typeof(NumberPad),
        new(false));

    /// <summary>The mask color property.</summary>
    public static readonly DependencyProperty MaskColorProperty = DependencyProperty.Register(
        nameof(MaskColor),
        typeof(Brush),
        typeof(NumberPad),
        new(Brushes.Black, UpdateMask));

    /// <summary>The use criss cross theme manager property.</summary>
    public static readonly DependencyProperty UseCrissCrossThemeManagerProperty = DependencyProperty.Register(
        nameof(UseCrissCrossThemeManager),
        typeof(bool?),
        typeof(NumberPad),
        new(null, UpdateTheme));

    /// <summary>Delay used before and after keypad fade operations.</summary>
    private const int CloseAnimationDelayMilliseconds = 20;

    /// <summary>Number of stored keypad margin values.</summary>
    private const int KeypadMarginCount = 4;

    /// <summary>Fallback scale when the owner is not scaled above its desired size.</summary>
    private const double ViewboxScaleFallback = 1.0;

    /// <summary>Horizontal spacing between the owner button and keypad.</summary>
    private const int KeypadHorizontalMargin = 10;

    /// <summary>Vertical offset used when positioning the keypad above the owner.</summary>
    private const int KeypadVerticalOffset = 100;

    /// <summary>Index of the top margin in the stored margin array.</summary>
    private const int MarginTopIndex = 1;

    /// <summary>Index of the left margin in the stored margin array.</summary>
    private const int MarginLeftIndex = 2;

    /// <summary>Owns the event subscriptions that end when the keypad closes.</summary>
    private readonly CompositeDisposable _disposables = [];

    /// <summary>The stored positioning offsets for the keypad grid.</summary>
    private readonly double[] _margin = new double[KeypadMarginCount];

    /// <summary>The values that change while the instance is in use.</summary>
    private NumberPadState _state;

    /// <summary>Initializes a new instance of the <see cref="NumberPad"/> class.</summary>
    /// <param name="newOwner">The button that owns this keypad and receives its input.</param>
    /// <exception cref="ArgumentNullException"><paramref name="newOwner"/> is null.</exception>
    public NumberPad(INumberPadButton newOwner)
    {
        _owner = newOwner ?? throw new ArgumentNullException(nameof(newOwner));

        DataContext = this;

        InitializeComponent();
    }

    /// <summary>Gets or sets the brush for the overlay behind the keypad. The default is black.</summary>
    [Description("Sets MaskColor of the Keypad")]
    [Category("Brush")]
    public Brush MaskColor
    {
        get => (Brush)GetValue(MaskColorProperty);
        set => SetValue(MaskColorProperty, value);
    }

    /// <summary>Gets or sets whether the keypad follows the CrissCross system theme watcher.</summary>
    /// <value><c>true</c> to register, <c>false</c> to stop watching at load, or null to leave registration unchanged.</value>
    [Description("Gets or sets a value indicating whether to use CrissCross Theme Manager or not")]
    [Category("Common")]
    public bool? UseCrissCrossThemeManager
    {
        get => (bool?)GetValue(UseCrissCrossThemeManagerProperty);
        set => SetValue(UseCrissCrossThemeManagerProperty, value);
    }

    /// <summary>Gets the scale to place the keypad by, which is never below the unscaled size.</summary>
    /// <param name="scaledWidth">The owner's width over the width it asked for, which is not a number before layout.</param>
    /// <returns>The scale.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double ScaleOf(double scaledWidth) => scaledWidth > ViewboxScaleFallback ? scaledWidth : ViewboxScaleFallback;

    /// <summary>Gets whether the mask behind the keypad shows. A debugger must be able to reach the window behind it.</summary>
    /// <param name="debugging">Whether a debugger is attached.</param>
    /// <param name="hidden">Whether the mask was asked to be hidden.</param>
    /// <returns>The visibility of the mask.</returns>
    internal static Visibility MaskVisibility(bool debugging, bool hidden) => debugging || hidden ? Visibility.Collapsed : Visibility.Visible;

    /// <summary>Gets the initial value for the configured range.</summary>
    /// <param name="minimum">The optional lower limit.</param>
    /// <param name="maximum">The optional upper limit.</param>
    /// <returns>The positive lower limit or negative upper limit, if present. Otherwise, returns zero.</returns>
    internal static double GetInitialValue(double? minimum, double? maximum)
    {
        if (minimum > 0)
        {
            return minimum.GetValueOrDefault();
        }

        return maximum < 0 ? maximum.GetValueOrDefault() : 0;
    }

    /// <summary>Digit Pressed on key pad.</summary>
    /// <param name="sender">Digit button pressed.</param>
    /// <param name="e">Routed Event Arguments.</param>
    protected void DigitPress(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button button)
        {
            return;
        }

        HandleDigitPress(button.Tag.ToString()!);
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release
    /// only unmanaged resources.</param>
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

        _state.LimitsTimer!.Stop();
        _disposables.Dispose();
        Close();
    }

    /// <summary>Updates the overlay background when the brush changes.</summary>
    /// <param name="d">The keypad whose overlay brush changed.</param>
    /// <param name="e">The change data containing the new brush.</param>
    private static void UpdateMask(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var c = (NumberPad)d;

        c.MaskColor = (Brush)e.NewValue;
        c.Mask.Background = (Brush)e.NewValue;
    }

    /// <summary>Registers the keypad with the theme watcher or schedules its removal on load.</summary>
    /// <param name="d">The keypad whose theme setting changed.</param>
    /// <param name="e">The change data containing the new theme setting.</param>
    private static void UpdateTheme(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var c = (NumberPad)d;
        if ((bool)e.NewValue)
        {
            SystemThemeWatcher.Watch(c);
        }
        else
        {
            _ = EventSignal
                .From<RoutedEventHandler, RoutedEventArgs>(
                    static handler => handler.Invoke,
                    handler => c.Loaded += handler,
                    handler => c.Loaded -= handler)
                .Take(1)
                .Subscribe(_ => SystemThemeWatcher.UnWatch(c))
                .DisposeWith(c._disposables);
        }
    }

    /// <summary>Handles keypad digit commands.</summary>
    /// <param name="key">The selected keypad command or digit.</param>
    private void HandleDigitPress(string key)
    {
        if (key == ".")
        {
            AppendDecimalSeparator();
        }
        else if (key == "-")
        {
            InvertValue(key);
        }
        else
        {
            AddDigit(key);
        }
    }

    /// <summary>Appends a decimal separator to the displayed value when a value exists.</summary>
    private void AppendDecimalSeparator()
    {
        if (Value.Value is not { } value)
        {
            return;
        }

        // The digits are parsed with the current culture, where a full stop can group thousands.
        var separator = System.Globalization.NumberFormatInfo.CurrentInfo.NumberDecimalSeparator;
        _state = _state with { CurrentValue = NumberEntry.AppendSeparator($"{(int)value}", separator) };
    }

    /// <summary>Adds the digit.</summary>
    /// <param name="key">The key.</param>
    private void AddDigit(string key)
    {
        _state = _state with { CurrentValue = NumberEntry.AppendDigit(_state.CurrentValue!, key) };
        if (double.TryParse(_state.CurrentValue, out var value))
        {
            Value.Value = CheckTheLimits(value);
        }

        _state = _state with { CurrentValue = Value.Text };
    }

    /// <summary>Clear Button Clicked.</summary>
    private void ClearValues()
    {
        Value.Value = double.NaN;
        Value.Text = string.Empty;
        _state = _state with { CurrentValue = string.Empty };
    }

    /// <summary>Starts closing the keypad.</summary>
    private void CloseKeypad() => _ = CloseKeypadAsync();

    /// <summary>Closes the keypad after its transition completes.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task CloseKeypadAsync()
    {
        ClearValues();
        await Task.Delay(CloseAnimationDelayMilliseconds).ConfigureAwait(true);
        FadeOut();
        Value.Value = GetInitialValue(Value.Minimum, Value.Maximum);
        var currentValue = Value.Value.Value.ToString(CultureInfo.InvariantCulture);
        _state = _state with { CurrentValue = currentValue };
        _owner.DisposeKeypad();
        await Task.Delay(CloseAnimationDelayMilliseconds).ConfigureAwait(true);
        ReleaseOwner();
    }

    /// <summary>Checks the limits.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Checked Limits.</returns>
    private double CheckTheLimits(double value)
    {
        Accept.IsEnabled = true;
        if (value > _owner.Maximum || value < _owner.Minimum)
        {
            _state.LimitsTimer!.Start();
            Accept.IsEnabled = false;
        }

        return value;
    }

    /// <summary>Starts accepting the current result.</summary>
    private void AcceptResult() => _ = AcceptResultAsync();

    /// <summary>Accepts the current result and completes the keypad transition.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task AcceptResultAsync()
    {
        if (Value.Value.HasValue)
        {
            _owner.UserChanged = true;
            var check = CheckTheLimits(Value.Value.Value);
            if (!Accept.IsEnabled)
            {
                return;
            }

            if (_owner.UseSeperateEditValue)
            {
                _owner.EditedValue = check;
            }
            else
            {
                _owner.Value = check;
                _owner.EditedValue = check;
            }

            _owner.DisposeKeypad();
        }

        ClearValues();
        await Task.Delay(CloseAnimationDelayMilliseconds).ConfigureAwait(true);
        FadeOut();
        await Task.Delay(CloseAnimationDelayMilliseconds).ConfigureAwait(true);
        ReleaseOwner();
    }

    /// <summary>Disables the owner while the keypad is open.</summary>
    /// <remarks>A binding on <see cref="UIElement.IsEnabled"/> of an owner that is an element stays in place.</remarks>
    private void HoldOwner()
    {
        switch (_owner)
        {
            case NumericPushButton button:
                {
                    button.HoldForKeypad(true);
                    break;
                }

            case UIElement element:
                {
                    element.SetCurrentValue(UIElement.IsEnabledProperty, BooleanBoxes.Of(false));
                    break;
                }

            default:
                {
                    _state = _state with { OwnerWasEnabled = _owner.IsEnabled };
                    _owner.IsEnabled = false;
                    break;
                }
        }
    }

    /// <summary>Gives the owner back what it had before the keypad opened.</summary>
    private void ReleaseOwner()
    {
        switch (_owner)
        {
            case NumericPushButton button:
                {
                    button.HoldForKeypad(false);
                    break;
                }

            case UIElement element:
                {
                    // Reads the property again from what the app set, which drops the value of HoldOwner.
                    element.InvalidateProperty(UIElement.IsEnabledProperty);
                    break;
                }

            default:
                {
                    _owner.IsEnabled = _state.OwnerWasEnabled;
                    break;
                }
        }
    }

    /// <summary>Makes the keypad visible and moves focus to it.</summary>
    private void FadeIn()
    {
        Visibility = Visibility.Visible;
        _ = Focus();
    }

    /// <summary>Collapses the keypad and disposes it.</summary>
    private void FadeOut()
    {
        Visibility = Visibility.Collapsed;
        Dispose();
    }

    /// <summary>Toggles the sign in the edit text and applies it if it parses as a number.</summary>
    /// <param name="key">The minus sign used to switch between negative and positive input.</param>
    private void InvertValue(string key)
    {
        var typed = _state.CurrentValue!;
        var currentValue = typed.Contains(key) ? typed.Remove(0, 1) : $"{key}{Value.Value}";
        _state = _state with { CurrentValue = currentValue };

        if (!double.TryParse(_state.CurrentValue, out var value))
        {
            return;
        }

        Value.Value = value;
    }

    /// <summary>Shows the keypad, resets the edit value and positions it beside the owner button when possible.</summary>
    private void Showkeypad()
    {
        Mask.Visibility = MaskVisibility(Debugger.IsAttached, HideMask);
        Mask.Background = MaskColor;
        FadeIn();
        _state = _state with { CurrentValue = string.Empty };
        Value.Value = GetInitialValue(_owner.Minimum, _owner.Maximum);

        if (
            _owner is not System.Windows.Controls.Button button
            || Window.GetWindow(button) is not { } window
            || PresentationSource.FromVisual(button) is not { } presentationSource)
        {
            return;
        }

        WindowStartupLocation = WindowStartupLocation.Manual;
        ApplyOwnerWindowBounds(window);

        Width = window.ActualWidth;
        Height = window.ActualHeight;

        var ownerPosition = button.TransformToAncestor(presentationSource.RootVisual).Transform(new(0, 0));
        SetTopMargin(window, ownerPosition);
        SetLeftMargin(button, window, ownerPosition);

        WGrid.Margin = new(_margin[MarginLeftIndex], _margin[MarginTopIndex], 0, 0);
    }

    /// <summary>Handles digit, sign, decimal, accept and cancel keys while the keypad is open.</summary>
    /// <param name="e">The pressed key and its routed event data.</param>
    private void Window_PreviewKeyDown(KeyEventArgs e)
    {
        if (NumberEntry.DigitFor(e.Key - Key.D0, e.Key - Key.NumPad0) is { } digit)
        {
            if (!_state.HasFocus)
            {
                AddDigit(digit);
            }

            return;
        }

        if (e.Key is Key.Enter or Key.Return)
        {
            AcceptResult();
        }
        else if (e.Key == Key.Escape)
        {
            CloseKeypad();
        }
        else if (e.Key == Key.OemMinus)
        {
            InvertValue("-");
        }
        else if (e.Key is Key.OemPeriod or Key.Decimal)
        {
            AppendDecimalSeparator();
        }
    }

    /// <summary>Applies bounds from the owner window to the keypad.</summary>
    /// <param name="window">The owner window.</param>
    private void ApplyOwnerWindowBounds(System.Windows.Window window)
    {
        if (window.WindowState == WindowState.Maximized)
        {
            WindowInteropHelper wih = new(window);
            if (
                User32.MonitorFromWindow(wih.Handle, User32.MONITOR_DEFAULTTONEAREST) is IntPtr monitor
                && monitor != IntPtr.Zero)
            {
                var monitorInfo = new User32.NativeMonitorInfo();
                _ = User32.GetMonitorInfo(monitor, ref monitorInfo);

                Left = monitorInfo.Monitor.Left;
                Top = monitorInfo.Monitor.Top;
            }

            return;
        }

        Top = window.Top;
        Left = window.Left;
        Topmost = true;
    }

    /// <summary>Sets the keypad left margin beside the owner button.</summary>
    /// <param name="button">The owner button.</param>
    /// <param name="window">The owner window.</param>
    /// <param name="ownerPosition">The owner position.</param>
    private void SetLeftMargin(System.Windows.Controls.Button button, System.Windows.Window window, Point ownerPosition)
    {
        var element = button.TryFindParent<Viewbox>();
        if (element is not null)
        {
            var scaledWidth = element.ActualWidth / element.Child.DesiredSize.Width;
            _margin[MarginLeftIndex] = ownerPosition.X + (button.ActualWidth * ScaleOf(scaledWidth)) + KeypadHorizontalMargin;
        }
        else
        {
            _margin[MarginLeftIndex] = ownerPosition.X + button.ActualWidth + KeypadHorizontalMargin;
        }

        _margin[MarginLeftIndex] =
            (_margin[MarginLeftIndex] + WGrid.Width) > (window.ActualWidth - KeypadHorizontalMargin)
                ? ownerPosition.X - WGrid.Width
                : _margin[MarginLeftIndex];
        _margin[MarginLeftIndex] =
            _margin[MarginLeftIndex] > (window.ActualWidth - KeypadHorizontalMargin)
                ? window.ActualWidth - WGrid.Width - KeypadHorizontalMargin
                : _margin[MarginLeftIndex];
    }

    /// <summary>Sets the keypad top margin near the owner button.</summary>
    /// <param name="window">The owner window.</param>
    /// <param name="ownerPosition">The owner position.</param>
    private void SetTopMargin(System.Windows.Window window, Point ownerPosition) => _margin[MarginTopIndex] = Math.Min(
            ownerPosition.Y - KeypadVerticalOffset,
            window.ActualHeight - WGrid.Height - KeypadHorizontalMargin);
}
