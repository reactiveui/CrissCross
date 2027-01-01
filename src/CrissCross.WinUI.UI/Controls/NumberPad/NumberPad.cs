// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using Windows.System;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Appearance;
#else
using CrissCross.WinUI.UI.Appearance;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows number keys over the window of a button, and gives the entered number to the button.</summary>
/// <remarks>The pad opens when it is created and closes when the user accepts or cancels, or when it is disposed.</remarks>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = PartPad, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PartMask, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PartValueHost, Type = typeof(ContentPresenter))]
[TemplatePart(Name = PartUnitHost, Type = typeof(ContentPresenter))]
[TemplatePart(Name = PartAcceptButton, Type = typeof(Control))]
public partial class NumberPad : Control, IDisposable
{
    /// <summary>Identifies the <see cref="HideMask"/> dependency property.</summary>
    public static readonly DependencyProperty HideMaskProperty = DependencyProperty.Register(
        nameof(HideMask),
        typeof(bool),
        typeof(NumberPad),
        new(false, static (d, _) => ((NumberPad)d).UpdateMask()));

    /// <summary>Identifies the <see cref="MaskColor"/> dependency property.</summary>
    public static readonly DependencyProperty MaskColorProperty = DependencyProperty.Register(
        nameof(MaskColor),
        typeof(Brush),
        typeof(NumberPad),
        new(null));

    /// <summary>Identifies the <see cref="UseCrissCrossThemeManager"/> dependency property.</summary>
    public static readonly DependencyProperty UseCrissCrossThemeManagerProperty = DependencyProperty.Register(
        nameof(UseCrissCrossThemeManager),
        typeof(bool?),
        typeof(NumberPad),
        new(null, static (d, e) => ((NumberPad)d).UpdateThemeWatcher((bool?)e.NewValue)));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(ICommand),
        typeof(NumberPad),
        new(null));

    /// <summary>The template part with the keys.</summary>
    private const string PartPad = "PART_Pad";

    /// <summary>The template part that covers the window behind the keys.</summary>
    private const string PartMask = "PART_Mask";

    /// <summary>The template part that shows <see cref="Value"/>.</summary>
    private const string PartValueHost = "PART_ValueHost";

    /// <summary>The template part that shows <see cref="Unit"/>.</summary>
    private const string PartUnitHost = "PART_UnitHost";

    /// <summary>The template part that accepts the number.</summary>
    private const string PartAcceptButton = "PART_AcceptButton";

    /// <summary>The key code of the minus key in the main part of the keyboard.</summary>
    private const VirtualKey MinusKey = (VirtualKey)0xBD;

    /// <summary>The key code of the comma key in the main part of the keyboard.</summary>
    private const VirtualKey CommaKey = (VirtualKey)0xBC;

    /// <summary>The key code of the period key in the main part of the keyboard.</summary>
    private const VirtualKey PeriodKey = (VirtualKey)0xBE;

    /// <summary>The font size of the number and the unit.</summary>
    private const double EntryFontSize = 19D;

    /// <summary>Shows the pad over the window of the owner.</summary>
    private readonly Popup _popup = new();

    /// <summary>The values that change.</summary>
    private NumberPadState _state = new() { Entry = string.Empty, IsNewEntry = true };

    /// <summary>Initializes a new instance of the <see cref="NumberPad"/> class and opens the pad.</summary>
    /// <param name="newOwner">The button that owns this keypad and receives its input.</param>
    /// <exception cref="ArgumentNullException"><paramref name="newOwner"/> is null.</exception>
    public NumberPad(INumberPadButton newOwner)
    {
        ArgumentExceptionHelper.ThrowIfNull(newOwner);

        _owner = newOwner;
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(NumberPad));
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(HandleKey));
        Unit.Content = _owner.Units;
        Value.Value = NumberPadEntry.GetInitialValue(_owner.Minimum, _owner.Maximum);
        _state = _state with { Entry = Value.Text };
        Value.TextChanged += OnValueTextChanged;
        Loaded += static (sender, _) => ((NumberPad)sender).Focus(FocusState.Programmatic);
        _owner.IsEnabled = false;
        Show();
    }

    /// <summary>Gets the input that shows the number.</summary>
    public NumberBox Value { get; } = new() { FontSize = EntryFontSize, SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Hidden, TextAlignment = TextAlignment.Right };

    /// <summary>Gets the label that shows the unit.</summary>
    public Label Unit { get; } = new() { FontSize = EntryFontSize };

    /// <summary>Gets or sets the brush for the overlay behind the keypad. The default is black.</summary>
    public Brush MaskColor
    {
        get => (Brush)GetValue(MaskColorProperty);
        set => SetValue(MaskColorProperty, value);
    }

    /// <summary>Gets or sets whether the window of the pad follows the theme of the system. True starts to follow it, false stops, and null changes nothing.</summary>
    public bool? UseCrissCrossThemeManager
    {
        get => (bool?)GetValue(UseCrissCrossThemeManagerProperty);
        set => SetValue(UseCrissCrossThemeManagerProperty, value);
    }

    /// <summary>Gets the command that the buttons of the template run. Its parameter is a digit, ".", "-", "accept", "cancel" or "clear".</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets the digit of a key.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The digit, or null if the key is not a digit key.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string? GetDigit(VirtualKey key) =>
        CrissCross.ControlRules.NumberEntry.DigitFor(key - VirtualKey.Number0, key - VirtualKey.NumberPad0);

    /// <summary>Gets what a key of the keyboard enters.</summary>
    /// <param name="key">The key.</param>
    /// <returns>A digit, the minus sign or the decimal point, or null if the key enters nothing.</returns>
    internal static string? GetKeyText(VirtualKey key) => key switch
    {
        MinusKey or VirtualKey.Subtract => NumberPadEntry.Minus,
        PeriodKey or CommaKey or VirtualKey.Decimal => ".",
        _ => GetDigit(key),
    };

    /// <summary>Gets what a key press on the pad does.</summary>
    /// <param name="key">The key.</param>
    /// <param name="inputHasFocus">True if the input of the number has the focus. It then reads the other keys itself.</param>
    /// <returns>"accept", "cancel", the text that the key enters, or null if the pad leaves the key alone.</returns>
    internal static string? GetKeyCommand(VirtualKey key, bool inputHasFocus) => key switch
    {
        VirtualKey.Enter => "accept",
        VirtualKey.Escape => "cancel",
        _ => inputHasFocus ? null : GetKeyText(key),
    };

    /// <summary>Checks whether a position relative to the keys is on them.</summary>
    /// <param name="position">The position.</param>
    /// <param name="width">The width of the keys.</param>
    /// <param name="height">The height of the keys.</param>
    /// <returns>True if the position is on the keys, their edges included.</returns>
    internal static bool IsWithin(Point position, double width, double height) =>
        position.X >= 0D && position.X <= width && position.Y >= 0D && position.Y <= height;

    /// <summary>Cancels the pad for a press beside its keys.</summary>
    /// <param name="pad">The pad.</param>
    /// <param name="positionIn">Gets the position of the press relative to an element.</param>
    /// <returns>Whether the pad used the press.</returns>
    internal static bool HandlePress(NumberPad pad, Func<UIElement, Point> positionIn)
    {
        if (pad._state.Pad is not { } keys)
        {
            return false;
        }

        if (!IsWithin(positionIn(keys), keys.ActualWidth, keys.ActualHeight))
        {
            pad.Cancel();
        }

        return true;
    }

    /// <summary>Enters, accepts or cancels for a key.</summary>
    /// <param name="pad">The pad.</param>
    /// <param name="key">The pressed key.</param>
    /// <returns>Whether the pad used the key.</returns>
    internal static bool HandleKeyDown(NumberPad pad, VirtualKey key)
    {
        if (GetKeyCommand(key, pad.Value.FocusState != FocusState.Unfocused) is not { } command)
        {
            return false;
        }

        pad.HandleKey(command);
        return true;
    }

    /// <summary>Changes the entry by one button of the pad.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="isNewEntry">True if nothing was typed yet, so a digit replaces the entry.</param>
    /// <param name="key">A digit, ".", "-" or "clear".</param>
    /// <param name="separator">The decimal separator to show.</param>
    /// <returns>The new entry.</returns>
    internal static string EditEntry(string entry, bool isNewEntry, string key, string separator) => key switch
    {
        "clear" => string.Empty,
        "." => NumberPadEntry.AppendSeparator(entry, separator),
        NumberPadEntry.Minus => NumberPadEntry.ToggleSign(entry),
        _ => NumberPadEntry.AppendDigit(isNewEntry ? string.Empty : entry, key),
    };

    /// <summary>Reads the unit and the limits from the owner again.</summary>
    internal void Refresh()
    {
        Unit.Content = _owner.Units;
        UpdateAcceptButton();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_state.ValueHost is not null)
        {
            _state.ValueHost.Content = null;
        }

        if (_state.UnitHost is not null)
        {
            _state.UnitHost.Content = null;
        }

        _state = _state with
        {
            Pad = GetTemplateChild(PartPad) as FrameworkElement,
            Mask = GetTemplateChild(PartMask) as FrameworkElement,
            ValueHost = GetTemplateChild(PartValueHost) as ContentPresenter,
            UnitHost = GetTemplateChild(PartUnitHost) as ContentPresenter,
            AcceptButton = GetTemplateChild(PartAcceptButton) as Control,
        };
        if (_state.ValueHost is not null)
        {
            _state.ValueHost.Content = Value;
        }

        if (_state.UnitHost is not null)
        {
            _state.UnitHost.Content = Unit;
        }

        UpdateMask();
        UpdatePosition();
        UpdateAcceptButton();
    }

    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e is null)
        {
            return;
        }

        e.Handled |= HandlePress(this, keys => e.GetCurrentPoint(keys).Position);
    }

    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    protected override void OnPreviewKeyDown(KeyRoutedEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e is null)
        {
            return;
        }

        e.Handled |= HandleKeyDown(this, e.Key);
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release
    /// only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0 || !disposing)
        {
            return;
        }

        Value.TextChanged -= OnValueTextChanged;
        if (_popup.XamlRoot is { } root)
        {
            root.Changed -= OnXamlRootChanged;
        }

        _popup.IsOpen = false;
        _popup.Child = null;
        _owner.IsEnabled = true;
        _ = (_owner as Control)?.Focus(FocusState.Programmatic);
    }

    /// <summary>Handles a button whose tag is a digit, a decimal point or a minus sign.</summary>
    /// <param name="sender">The button that was pressed.</param>
    /// <param name="e">The event data.</param>
    protected void DigitPress(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: { } tag })
        {
            return;
        }

        HandleKey(tag.ToString());
    }

    /// <summary>Handles a button of the pad.</summary>
    /// <param name="key">The digit or the name of the action.</param>
    private void HandleKey(string? key)
    {
        switch (key)
        {
            case null or "":
            {
                return;
            }

            case "accept":
            {
                Accept();
                return;
            }

            case "cancel":
            {
                Cancel();
                return;
            }

            default:
            {
                SetEntry(EditEntry(_state.Entry, _state.IsNewEntry, key, CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator));
                return;
            }
        }
    }

    /// <summary>Shows new text for the number.</summary>
    /// <param name="entry">The text.</param>
    private void SetEntry(string entry)
    {
        _state = _state with { IsNewEntry = false, Entry = entry };
        Value.Value = NumberPadEntry.Parse(entry, CultureInfo.CurrentCulture);

        // The input formats its value, which would drop a separator or a zero at the end.
        Value.Text = entry;
        UpdateAcceptButton();
    }

    /// <summary>Takes over text that the user typed in the input or that code set.</summary>
    /// <param name="sender">The input.</param>
    /// <param name="e">The event data.</param>
    private void OnValueTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.Equals(Value.Text, _state.Entry, StringComparison.Ordinal))
        {
            return;
        }

        _state = _state with { Entry = Value.Text };
        _state = _state with { IsNewEntry = _state.IsNewEntry && Value.FocusState == FocusState.Unfocused };
        UpdateAcceptButton();
    }

    /// <summary>Gives the number to the owner and closes, if the number is in the range of the owner.</summary>
    private void Accept()
    {
        if (NumberPadEntry.Parse(_state.Entry, CultureInfo.CurrentCulture) is not { } number
            || !NumberPadEntry.IsInRange(number, _owner.Minimum, _owner.Maximum))
        {
            return;
        }

        _owner.UserChanged = true;
        if (!_owner.UseSeperateEditValue)
        {
            _owner.Value = number;
        }

        _owner.EditedValue = number;
        Close();
    }

    /// <summary>Closes without a change to the owner.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Cancel() => Close();

    /// <summary>Lets the owner release the pad, then makes sure that the pad is closed.</summary>
    private void Close()
    {
        _owner.DisposeKeypad();
        Dispose();
    }

    /// <summary>Enables the accept button while the number is in the range of the owner.</summary>
    private void UpdateAcceptButton()
    {
        if (_state.AcceptButton is null)
        {
            return;
        }

        _state.AcceptButton.IsEnabled = NumberPadEntry.IsInRange(
            NumberPadEntry.Parse(_state.Entry, CultureInfo.CurrentCulture),
            _owner.Minimum,
            _owner.Maximum);
    }

    /// <summary>Shows or hides the overlay behind the keys.</summary>
    private void UpdateMask()
    {
        if (_state.Mask is null)
        {
            return;
        }

        _state.Mask.Visibility = HideMask ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>Opens the pad over the window of the owner.</summary>
    private void Show()
    {
        if (_owner is not FrameworkElement { XamlRoot: { } root } owner)
        {
            return;
        }

        RequestedTheme = owner.ActualTheme;
        AutomationProperties.SetName(this, "Number pad");
        _popup.XamlRoot = root;
        _popup.Child = this;
        root.Changed += OnXamlRootChanged;
        UpdatePosition();
        _popup.IsOpen = true;
    }

    /// <summary>Fits the pad to the window after the size of the window changes.</summary>
    /// <param name="sender">The root of the window content.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnXamlRootChanged(XamlRoot sender, XamlRootChangedEventArgs args) => UpdatePosition();

    /// <summary>Covers the window and puts the keys beside the owner.</summary>
    private void UpdatePosition()
    {
        if (_popup.XamlRoot is not { } root || _owner is not FrameworkElement owner)
        {
            return;
        }

        Width = root.Size.Width;
        Height = root.Size.Height;
        if (_state.Pad is null)
        {
            return;
        }

        var bounds = owner.TransformToVisual(null).TransformBounds(new(0D, 0D, owner.ActualWidth, owner.ActualHeight));
        var position = NumberPadEntry.GetPosition(bounds, root.Size, new(_state.Pad.Width, _state.Pad.Height));
        _state.Pad.Margin = new(position.X, position.Y, 0D, 0D);
    }

    /// <summary>Starts or stops following the theme of the system for the window of the owner.</summary>
    /// <param name="useThemeManager">True to start, false to stop, or null to change nothing.</param>
    private void UpdateThemeWatcher(bool? useThemeManager)
    {
        if (useThemeManager is null || _popup.XamlRoot is not { } root)
        {
            return;
        }

        var windows = UiApplication.Current.Windows;
        for (var index = 0; index < windows.Count; index++)
        {
            var window = windows[index];
            if (window.Content?.XamlRoot != root)
            {
                continue;
            }

            if (useThemeManager.Value)
            {
                SystemThemeWatcher.Watch(window);
            }
            else
            {
                SystemThemeWatcher.UnWatch(window);
            }

            return;
        }
    }
}
