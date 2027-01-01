// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a check box with custom symbols, command support and optional warning feedback.</summary>
/// <seealso cref="Control"/>
[DebuggerDisplay("{ToString(),nq}")]
public partial class CheckBoxModern : Control, ICommandSource, IDisposable
{
    /// <summary>Property for <see cref="CheckBackground"/>.</summary>
    public static readonly DependencyProperty CheckBackgroundProperty = DependencyProperty.Register(
        nameof(CheckBackground),
        typeof(Brush),
        typeof(CheckBoxModern),
        new(Brushes.White));

    /// <summary>Property for <see cref="IsCheckedBackground"/>.</summary>
    public static readonly DependencyProperty IsCheckedBackgroundProperty = DependencyProperty.Register(
        nameof(IsCheckedBackground),
        typeof(Brush),
        typeof(CheckBoxModern),
        new(Brushes.LightGray));

    /// <summary>Property for <see cref="CheckBoxTickFontSize"/>.</summary>
    public static readonly DependencyProperty CheckBoxTickFontSizeProperty = DependencyProperty.Register(
        nameof(CheckBoxTickFontSize),
        typeof(double),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(40D));

    /// <summary>Property for <see cref="Checked"/>.</summary>
    public static readonly DependencyProperty CheckedProperty = DependencyProperty.Register(
        nameof(Checked),
        typeof(bool),
        typeof(CheckBoxModern),
        new FrameworkPropertyMetadata(
            false,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            CheckedPropertyChanged));

    /// <summary>Property for <see cref="CommandParameter"/>.</summary>
    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        nameof(CommandParameter),
        typeof(object),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(null));

    /// <summary>Property for <see cref="Command"/>.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(null));

    /// <summary>Property for <see cref="CommandTarget"/>.</summary>
    public static readonly DependencyProperty CommandTargetProperty = DependencyProperty.Register(
        nameof(CommandTarget),
        typeof(IInputElement),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(null));

    /// <summary>Property for <see cref="DockSide"/>.</summary>
    public static readonly DependencyProperty DockSideProperty = DependencyProperty.Register(
        nameof(DockSide),
        typeof(Dock),
        typeof(CheckBoxModern),
        new(Dock.Left));

    /// <summary>Property for <see cref="RadioButtonStyle"/>.</summary>
    public static readonly DependencyProperty RadioButtonStyleProperty = DependencyProperty.Register(
        nameof(RadioButtonStyle),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false));

    /// <summary>Property for <see cref="Stroke"/>.</summary>
    public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
        nameof(Stroke),
        typeof(Brush),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(Brushes.Black));

    /// <summary>Property for <see cref="StrokeThickness"/>.</summary>
    public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
        nameof(StrokeThickness),
        typeof(double),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(1D));

    /// <summary>The RGB channel used for the disabled check background.</summary>
    private const byte DisabledColorChannel = 137;

    /// <summary>The blue RGB channel used for the hover check background.</summary>
    private const byte HoverBlueChannel = 253;

    /// <summary>The green RGB channel used for the hover check background.</summary>
    private const byte HoverGreenChannel = 230;

    /// <summary>The red RGB channel used for the hover check background.</summary>
    private const byte HoverRedChannel = 190;

    /// <summary>The fill of a disabled box. Frozen, so every box shares it.</summary>
    private static readonly SolidColorBrush _disabledBackground =
        CreateFrozenBrush(DisabledColorChannel, DisabledColorChannel, DisabledColorChannel);

    /// <summary>The fill of a box under the pointer. Frozen, so every box shares it.</summary>
    private static readonly SolidColorBrush _hoverBackground =
        CreateFrozenBrush(HoverRedChannel, HoverGreenChannel, HoverBlueChannel);

    /// <summary>Owns the input, load and command subscriptions.</summary>
    private readonly CompositeDisposable _disposables = [];

    /// <summary>Initializes static members of the <see cref="CheckBoxModern"/> class.</summary>
    static CheckBoxModern() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(CheckBoxModern),
            new FrameworkPropertyMetadata(typeof(CheckBoxModern)));

    /// <summary>Initializes a new instance of the <see cref="CheckBoxModern"/> class.</summary>
    public CheckBoxModern()
    {
        ObserveInput();
        ObserveLoaded();
        ObservePointerState();
    }

    /// <summary>Gets or sets the command that runs when the control accepts a check request.</summary>
    /// <remarks>The control checks whether the command can run using null. It runs the command with the parameter or the check result.</remarks>
    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the value passed to the command. If null, the control passes the check result.</summary>
    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets the command target exposed through <see cref="ICommandSource"/>.</summary>
    /// <remarks>The check box does not pass this target when it runs its command.</remarks>
    public IInputElement CommandTarget
    {
        get => (IInputElement)GetValue(CommandTargetProperty);
        set => SetValue(CommandTargetProperty, value);
    }

    /// <summary>Marks the control as disposed and releases its managed resources when requested.</summary>
    /// <param name="disposing">True to dispose the check result stream and subscriptions; otherwise, false.</param>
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
        _disposables.Dispose();
        _state.CommandSubscription?.Dispose();
    }

    /// <summary>Creates a brush that cannot change.</summary>
    /// <param name="red">The red channel.</param>
    /// <param name="green">The green channel.</param>
    /// <param name="blue">The blue channel.</param>
    /// <returns>The brush.</returns>
    private static SolidColorBrush CreateFrozenBrush(byte red, byte green, byte blue)
    {
        var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }

    /// <summary>Refreshes the displayed symbol when the checked state changes.</summary>
    /// <param name="d">The check box whose state changed.</param>
    /// <param name="e">The old and new checked values.</param>
    private static void CheckedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var chb = (CheckBoxModern)d;

        chb.TickText = chb.Checked ? GetIcon(chb.CheckedSymbol) : GetIcon(chb.UncheckedSymbol);
    }

    /// <summary>Resizes the check symbol and, if automatic sizing is on, the label.</summary>
    /// <param name="d">The check box whose size changed.</param>
    /// <param name="e">The property change containing the new box size.</param>
    private static void UpdateBoxSize(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var cb = (CheckBoxModern)d;

        cb.CheckBoxTickFontSize = (double)e.NewValue;
        if (!cb.AutoTextFontSize)
        {
            return;
        }

        cb.FontSize = cb.BoxSize * AutomaticFontSizeScale;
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
            cb.FontSize = cb.BoxSize * AutomaticFontSizeScale;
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

        var cb = (CheckBoxModern)d;

        cb.TickText = cb.Checked ? GetIcon(cb.CheckedSymbol) : GetIcon(cb.UncheckedSymbol);
    }

    /// <summary>Updates the indicator fill and starts or cancels the delayed disabled-state change.</summary>
    /// <param name="result">True when the control should show the enabled fill; otherwise, false.</param>
    /// <returns>A task that completes when any delayed update ends.</returns>
    private async Task EnableChange(bool result)
    {
        if (result)
        {
            CheckBackground = Brushes.White;
            _state = _state with { StartedTime = false };
        }
        else
        {
            CheckBackground = _disabledBackground;
            await StarTimer();
        }
    }

    /// <summary>Waits before requesting the configured disabled state, unless the control becomes enabled in the meantime.</summary>
    /// <returns>A task that completes after the wait and any check request.</returns>
    private async Task StarTimer()
    {
        _state = _state with { StartedTime = true };
        await Task.Delay(DisabledStateDelayMilliseconds);
        if (!_state.StartedTime || DisabledState == DisabledState.Ignore)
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

        // A click on a refusing command never gets here, and a box that lost its command still takes its disabled state.
        if (Command?.CanExecute(null) == true)
        {
            Command.Execute(CommandParameter ?? userStatus);
        }

        Checked = !TriggerDisabled && result;
        if (_isChecked.HasObservers)
        {
            _isChecked.OnNext(userStatus);
        }

        ValueChanged?.Invoke(this, userStatus);
    }
}
