// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a check box with custom symbols, command support and optional warning feedback.</summary>
/// <seealso cref="Control"/>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class CheckBoxModern : Control, IDisposable
{
    /// <summary>Property for <see cref="CheckBackground"/>.</summary>
    public static readonly DependencyProperty CheckBackgroundProperty = DependencyProperty.Register(
        nameof(CheckBackground),
        typeof(Brush),
        typeof(CheckBoxModern),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.White)));

    /// <summary>Property for <see cref="IsCheckedBackground"/>.</summary>
    public static readonly DependencyProperty IsCheckedBackgroundProperty = DependencyProperty.Register(
        nameof(IsCheckedBackground),
        typeof(Brush),
        typeof(CheckBoxModern),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.LightGray)));

    /// <summary>Property for <see cref="CheckBoxTickFontSize"/>.</summary>
    public static readonly DependencyProperty CheckBoxTickFontSizeProperty = DependencyProperty.Register(
        nameof(CheckBoxTickFontSize),
        typeof(double),
        typeof(CheckBoxModern),
        new(40D));

    /// <summary>Property for <see cref="Checked"/>.</summary>
    public static readonly DependencyProperty CheckedProperty = DependencyProperty.Register(
        nameof(Checked),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false, CheckedPropertyChanged));

    /// <summary>Property for <see cref="CommandParameter"/>.</summary>
    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        nameof(CommandParameter),
        typeof(object),
        typeof(CheckBoxModern),
        new(null));

    /// <summary>Property for <see cref="Command"/>.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(CheckBoxModern),
        new(null, static (d, e) => ((CheckBoxModern)d).OnCommandChanged(e.OldValue as ICommand, e.NewValue as ICommand)));

    /// <summary>Property for <see cref="DockSide"/>.</summary>
    public static readonly DependencyProperty DockSideProperty = DependencyProperty.Register(
        nameof(DockSide),
        typeof(Dock),
        typeof(CheckBoxModern),
        new(Dock.Left, static (d, _) => ((CheckBoxModern)d).UpdateStates()));

    /// <summary>Property for <see cref="RadioButtonStyle"/>.</summary>
    public static readonly DependencyProperty RadioButtonStyleProperty = DependencyProperty.Register(
        nameof(RadioButtonStyle),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false, static (d, _) => ((CheckBoxModern)d).UpdateStates()));

    /// <summary>Property for <see cref="Stroke"/>.</summary>
    public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
        nameof(Stroke),
        typeof(Brush),
        typeof(CheckBoxModern),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Black)));

    /// <summary>Property for <see cref="StrokeThickness"/>.</summary>
    public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
        nameof(StrokeThickness),
        typeof(double),
        typeof(CheckBoxModern),
        new(1D));

    /// <summary>The state of an unchecked box.</summary>
    private const string NormalState = "Normal";

    /// <summary>The state of an unchecked box below the pointer.</summary>
    private const string PointerOverState = "PointerOver";

    /// <summary>The state of an unchecked box that accepts no input.</summary>
    private const string DisabledVisualState = "Disabled";

    /// <summary>The state of a checked box.</summary>
    private const string CheckedState = "Checked";

    /// <summary>The smallest font size that automatic sizing sets.</summary>
    private const double SmallestFontSize = 0.001D;

    /// <summary>Initializes a new instance of the <see cref="CheckBoxModern"/> class.</summary>
    public CheckBoxModern()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(CheckBoxModern));
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<CheckBoxModern>(static element => element.OnUnloaded());
        IsEnabledChanged += (_, _) => UpdateEnabled();
    }

    /// <summary>Gets or sets the command that runs when the control accepts a check request.</summary>
    /// <remarks>The control checks whether the command can run using null. It runs the command with the parameter or the check result.</remarks>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the value passed to the command. If null, the control passes the check result.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets the visual state of a docked side, without building the name on each pointer move in or out.</summary>
    /// <param name="side">The side the text is docked to.</param>
    /// <returns>The state name.</returns>
    internal static string GetSideState(Dock side) => side switch
    {
        Dock.Left => "LeftSide",
        Dock.Top => "TopSide",
        Dock.Right => "RightSide",
        Dock.Bottom => "BottomSide",
        _ => $"{side}Side",
    };

    /// <summary>Gets the state of the check indicator.</summary>
    /// <param name="isChecked">Whether the box is checked.</param>
    /// <param name="isEnabled">Whether the control and its command accept input.</param>
    /// <param name="isPointerOver">Whether the pointer is over the control.</param>
    /// <returns>The name of the visual state.</returns>
    internal static string GetState(bool isChecked, bool isEnabled, bool isPointerOver)
    {
        if (isChecked)
        {
            return CheckedState;
        }

        if (!isEnabled)
        {
            return DisabledVisualState;
        }

        return isPointerOver ? PointerOverState : NormalState;
    }

    /// <summary>Shows or removes the hover fill.</summary>
    /// <param name="box">The check box.</param>
    /// <param name="isPointerOver">Whether the pointer is over the box.</param>
    internal static void SetPointerOver(CheckBoxModern box, bool isPointerOver)
    {
        box._state = box._state with { IsPointerOver = isPointerOver };
        box.UpdateStates();
    }

    /// <summary>Takes the focus and toggles the box for a press of the primary button.</summary>
    /// <param name="box">The check box.</param>
    /// <param name="isLeftButton">Whether the primary button is pressed.</param>
    /// <returns>Whether the press was used.</returns>
    internal static bool HandlePress(CheckBoxModern box, bool isLeftButton)
    {
        if (!isLeftButton)
        {
            return false;
        }

        _ = box.Focus(FocusState.Pointer);
        box.Toggle();
        return true;
    }

    /// <summary>Toggles the box for the space bar.</summary>
    /// <param name="box">The check box.</param>
    /// <param name="key">The pressed key.</param>
    /// <param name="isHandled">Whether something else already used the key.</param>
    /// <returns>Whether the key was used.</returns>
    internal static bool HandleKey(CheckBoxModern box, Windows.System.VirtualKey key, bool isHandled)
    {
        if (isHandled || key != Windows.System.VirtualKey.Space)
        {
            return false;
        }

        box.Toggle();
        return true;
    }

    /// <summary>Publishes the initial state and starts to track the command.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">Not used.</param>
    internal void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_state.IsLoaded || Volatile.Read(ref _disposedValue) != 0)
        {
            return;
        }

        _state = _state with { IsLoaded = true };
        if (_isChecked.HasObservers)
        {
            _isChecked.OnNext(new(false, Checked));
        }

        Command?.CanExecuteChanged += OnCanExecuteChanged;
        UpdateEnabled();
    }

    /// <summary>Marks the control as disposed and releases its managed resources when requested.</summary>
    /// <param name="disposing">True to dispose the check result stream and the command; otherwise, false.</param>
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

        _isChecked.Dispose();
        Command?.CanExecuteChanged -= OnCanExecuteChanged;
        _state.DisabledTimer?.Stop();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows the hover fill.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        SetPointerOver(this, true);
    }

    /// <summary>Restores the normal fill.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        SetPointerOver(this, false);
    }

    /// <summary>Requests the opposite checked state when the primary button is pressed.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerPressed(e);
        e.Handled |= HandlePress(this, e.GetCurrentPoint(this).Properties.IsLeftButtonPressed);
    }

    /// <summary>Requests the opposite checked state when the space bar is pressed.</summary>
    /// <param name="e">The key event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnKeyDown(e);
        e.Handled |= HandleKey(this, e.Key, e.Handled);
    }

    /// <summary>Refreshes the displayed symbol when the checked state changes.</summary>
    /// <param name="d">The check box whose state changed.</param>
    /// <param name="e">The old and new checked values.</param>
    private static void CheckedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var chb = (CheckBoxModern)d;
        chb.UpdateTick();
        chb.UpdateStates();
    }

    /// <summary>Resizes the check symbol and, if automatic sizing is on, the label.</summary>
    /// <param name="d">The check box whose size changed.</param>
    /// <param name="e">The property change containing the new box size.</param>
    private static void UpdateBoxSize(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var cb = (CheckBoxModern)d;

        // The template gives the tick this font size, and a shown box throws when the size is one WinUI refuses.
        var boxSize = (double)e.NewValue;
        if (boxSize is >= SmallestFontSize and <= float.MaxValue)
        {
            cb.CheckBoxTickFontSize = boxSize;
        }

        if (!cb.AutoTextFontSize)
        {
            return;
        }

        cb.ScaleFontSize();
    }

    /// <summary>Scales the label when automatic sizing is enabled, or restores the saved font size when it is disabled.</summary>
    /// <param name="d">The check box whose automatic sizing setting changed.</param>
    /// <param name="e">The property change containing the new sizing setting.</param>
    private static void UpdateFontSize(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var cb = (CheckBoxModern)d;
        if ((bool)e.NewValue)
        {
            cb._state = cb._state with { LastFontSize = cb.FontSize };
            cb.ScaleFontSize();
        }
        else
        {
            cb.FontSize = cb._state.LastFontSize;
        }
    }

    /// <summary>Refreshes the glyph for the current checked state when either configured symbol changes.</summary>
    /// <param name="d">The check box whose symbol changed.</param>
    /// <param name="eventArgs">The property change. The callback reads both symbols from the check box.</param>
    private static void UpdateTickSymbol(DependencyObject d, DependencyPropertyChangedEventArgs eventArgs)
    {
        _ = eventArgs;
        ((CheckBoxModern)d).UpdateTick();
    }

    /// <summary>Selects the symbol of the current checked state.</summary>
    private void UpdateTick() => TickText = GetIcon(Checked ? CheckedSymbol : UncheckedSymbol);

    /// <summary>Sizes the label to the box.</summary>
    private void ScaleFontSize()
    {
        var size = BoxSize * AutomaticFontSizeScale;

        // WinUI keeps a font size in single precision and refuses zero, so a box too small or too large to give
        // a usable size leaves the label as it is.
        if (size is >= SmallestFontSize and <= float.MaxValue)
        {
            FontSize = size;
        }
    }

    /// <summary>Applies the visual states.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, GetState(Checked, AcceptsInput(), _state.IsPointerOver), false);
        _ = VisualStateManager.GoToState(this, RadioButtonStyle ? "Round" : "Square", false);
        _ = VisualStateManager.GoToState(this, GetSideState(DockSide), false);
    }

    /// <summary>Checks whether the control and its command accept input.</summary>
    /// <returns>True if the control is enabled and it has no command or the command can run; otherwise, false.</returns>
    private bool AcceptsInput() => IsEnabled && Command?.CanExecute(null) != false;

    /// <summary>Requests the opposite checked state after user input.</summary>
    private void Toggle()
    {
        if (!AcceptsInput())
        {
            return;
        }

        UpdateValue(true, !Checked);
    }

    /// <summary>Stops tracking the command, so that a long-lived command does not keep the control alive.</summary>
    private void OnUnloaded()
    {
        _state = _state with { IsLoaded = false, IsPointerOver = false };
        _state.DisabledTimer?.Stop();
        Command?.CanExecuteChanged -= OnCanExecuteChanged;
    }

    /// <summary>Tracks a new command.</summary>
    /// <param name="oldCommand">The previous command.</param>
    /// <param name="newCommand">The new command.</param>
    private void OnCommandChanged(ICommand? oldCommand, ICommand? newCommand)
    {
        oldCommand?.CanExecuteChanged -= OnCanExecuteChanged;
        if (!_state.IsLoaded)
        {
            return;
        }

        newCommand?.CanExecuteChanged += OnCanExecuteChanged;
        UpdateEnabled();
    }

    /// <summary>Applies the new state of the command.</summary>
    /// <param name="sender">The command.</param>
    /// <param name="e">Not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnCanExecuteChanged(object? sender, EventArgs e) => UpdateEnabled();

    /// <summary>Shows the enabled state and starts or cancels the delayed disabled-state change.</summary>
    private void UpdateEnabled()
    {
        UpdateStates();
        if (!_state.IsLoaded || AcceptsInput())
        {
            _state.DisabledTimer?.Stop();
            return;
        }

        if (_state.DisabledTimer is null)
        {
            DispatcherTimer? disabledTimer = new() { Interval = TimeSpan.FromMilliseconds(DisabledStateDelayMilliseconds) };
            _state = _state with { DisabledTimer = disabledTimer };
            _state.DisabledTimer.Tick += OnDisabledTimerTick;
        }

        _state.DisabledTimer.Start();
    }

    /// <summary>Requests the configured disabled state.</summary>
    /// <param name="sender">The timer.</param>
    /// <param name="e">Not used.</param>
    private void OnDisabledTimerTick(object? sender, object e)
    {
        // Only the timer of the state raises this.
        _state.DisabledTimer!.Stop();
        if (DisabledState == DisabledState.Ignore)
        {
            return;
        }

        UpdateValue(false, DisabledState == DisabledState.Checked);
    }

    /// <summary>Runs the command if allowed, updates the check state and publishes the accepted request.</summary>
    /// <param name="userClicked">True for a request from a user click; otherwise, false.</param>
    /// <param name="result">The requested checked state.</param>
    private void UpdateValue(bool userClicked, bool result)
    {
        var userStatus = new CheckBoxResultEventArgs(userClicked, result);

        if (Command is not null)
        {
            if (Command.CanExecute(null))
            {
                Command.Execute(CommandParameter ?? userStatus);
            }
            else if (DisabledState == DisabledState.Ignore)
            {
                return;
            }
        }

        Checked = !TriggerDisabled && result;
        if (_isChecked.HasObservers)
        {
            _isChecked.OnNext(userStatus);
        }

        ValueChanged?.Invoke(this, userStatus);
    }
}
