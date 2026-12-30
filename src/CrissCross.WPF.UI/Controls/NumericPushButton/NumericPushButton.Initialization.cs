// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Threading;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains numeric push-button initialization behavior.</summary>
public partial class NumericPushButton
{
    /// <summary>Holds the button disabled while its keypad is open, without writing <see cref="UIElement.IsEnabled"/>.</summary>
    /// <param name="held">Whether a keypad is open.</param>
    internal void HoldForKeypad(bool held)
    {
        _state = _state with { KeypadHeld = held };
        CoerceValue(IsEnabledProperty);
    }

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        ConfigureShowKeypadCommand();
        ConfigureTimers();
        ObserveLoaded();
    }

    /// <summary>Disables a button that holds a keypad open, and watches what the button would be without it.</summary>
    /// <param name="d">The button.</param>
    /// <param name="requested">What the app asks <see cref="UIElement.IsEnabled"/> to be.</param>
    /// <returns>Whether the button is enabled.</returns>
    private static object CoerceKeypadEnabled(DependencyObject d, object requested)
    {
        var button = (NumericPushButton)d;
        button.CloseKeypadWhenUnusable((bool)requested);
        return button._state.KeypadHeld ? false : InheritedIsEnabled(d, requested);
    }

    /// <summary>Configures the keypad command.</summary>
    private void ConfigureShowKeypadCommand()
    {
        ShowKeypad = ReactiveCommand.Create(static () => { });
        _keypadDisposable.Add(
            ShowKeypad.Subscribe(_ =>
            {
                var maskColor = MaskColor;
                var useThemeManager = UseCrissCrossThemeManager;
                var keypad = new NumberPad(this) { MaskColor = maskColor, UseCrissCrossThemeManager = useThemeManager };
                _state = _state with { Keypad = keypad };
            }));
    }

    /// <summary>Configures keypad state timers.</summary>
    private void ConfigureTimers()
    {
        // Disabling the button starts this timer. The constructor that takes the handler would start it at once.
        DispatcherTimer isEnabledFalseTimer = new(DispatcherPriority.Normal, Dispatcher) { Interval = TimeSpan.FromMilliseconds(IsEnabledFalseDelayMilliseconds) };
        isEnabledFalseTimer.Tick += (_, _) =>
        {
            _state.IsEnabledFalseTimer.Stop();

            // The timer only runs while a keypad is open: disposing of the keypad stops it.
            _state.Keypad!.Visibility = Visibility.Collapsed;
            DisposeKeypad();
        };
        _state = _state with { IsEnabledFalseTimer = isEnabledFalseTimer };
        DispatcherTimer errrorTimer = new(
            TimeSpan.FromSeconds(ErrorVisibilityDelaySeconds),
            DispatcherPriority.Normal,
            (_, _) =>
            {
                _state.ErrrorTimer.Stop();
                SetCurrentValue(ErrorVisibleProperty, Visibility.Collapsed);
            },
            Dispatcher);
        _state = _state with { ErrrorTimer = errrorTimer };
    }

    /// <summary>Observes control loading.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ObserveLoaded() =>
        _keypadDisposable.Add(
            EventSignal
                .From<RoutedEventHandler, RoutedEventArgs>(
                    static handler => handler.Invoke,
                    handler => Loaded += handler,
                    handler => Loaded -= handler)
                .Subscribe(_ => HandleLoaded()));

    /// <summary>Handles control loading.</summary>
    private void HandleLoaded()
    {
        _ = this.UpdateSpinButtonContent();
        if (_valueD.HasObservers)
        {
            _valueD.OnNext(new(UserChanged, Value));
        }

        if (_valueF.HasObservers)
        {
            _valueF.OnNext(new(UserChanged, (float)Value));
        }
    }

    /// <summary>Closes an open keypad after a delay when the app or the command of the button switches the button off.</summary>
    /// <param name="requested">What the app asks <see cref="UIElement.IsEnabled"/> to be.</param>
    /// <remarks>Only a button with a command closes its keypad this way.</remarks>
    private void CloseKeypadWhenUnusable(bool requested)
    {
        if (_state.Keypad is null || Command is null)
        {
            return;
        }

        if (requested && IsEnabledCore)
        {
            _state.IsEnabledFalseTimer.Stop();
        }
        else if (!_state.IsEnabledFalseTimer.IsEnabled)
        {
            _state.IsEnabledFalseTimer.Start();
        }
    }
}
