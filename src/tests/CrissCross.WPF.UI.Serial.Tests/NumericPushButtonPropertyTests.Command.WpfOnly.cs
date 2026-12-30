// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the keypad of a number button that has a command.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>Verifies the keypad stays open while the command is available.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowKeypad_OfAButtonWithACommand_StaysOpen()
    {
        bool kept = default;
        var button = LoadedButton(new SwitchableCommand());
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);
        _ = await OpenedKeypad(earlier);
        kept = await KeepsKeypad(button, earlier);
        button.Dispose();

        await Assert.That(kept).IsTrue().Because("the keypad disabling its own button must not close it");
    }

    /// <summary>Verifies the keypad closes when the command stops being available, and the button follows the command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowKeypad_ClosesWhenTheCommandStopsBeingAvailable()
    {
        Drawn<bool, bool, bool> seen = default;
        SwitchableCommand command = new();
        var button = LoadedButton(command);
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);
        var keypad = await OpenedKeypad(earlier);

        command.Allow(false);
        var closed = await UiWait.Until(keypad, () => keypad.Visibility == Visibility.Collapsed, UIElement.VisibilityProperty);
        var disabled = !button.IsEnabled;
        command.Allow(true);
        seen = Drawn.Of(closed, disabled, button.IsEnabled);
        button.Dispose();

        using (Assert.Multiple())
        {
            await Assert.That(seen.First).IsTrue();
            await Assert.That(seen.Second).IsTrue().Because("the command is not available");
            await Assert.That(seen.Third).IsTrue().Because("the command is available again");
        }
    }

    /// <summary>Verifies a command that is unavailable only for a moment leaves the keypad open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowKeypad_StaysOpenWhenTheCommandIsBackAtOnce()
    {
        bool kept = default;
        SwitchableCommand command = new();
        var button = LoadedButton(command);
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);
        _ = await OpenedKeypad(earlier);

        command.Allow(false);
        command.Allow(true);
        kept = await KeepsKeypad(button, earlier);
        button.Dispose();

        await Assert.That(kept).IsTrue();
    }

    /// <summary>Verifies a binding on <see cref="UIElement.IsEnabled"/> is still there after a keypad opened and closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowKeypad_LeavesABindingOnIsEnabled()
    {
        Drawn<bool, bool, bool, bool, bool> seen = default;
        System.Windows.Controls.CheckBox source = new() { IsChecked = true };
        var button = LoadedButton(new SwitchableCommand());
        _ = System.Windows.Data.BindingOperations.SetBinding(
            button,
            UIElement.IsEnabledProperty,
            new System.Windows.Data.Binding(nameof(source.IsChecked)) { Source = source });
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);
        _ = await OpenedKeypad(earlier);

        var held = !button.IsEnabled;
        button.DisposeKeypad();
        var released = button.IsEnabled;
        var bound = System.Windows.Data.BindingOperations.IsDataBound(button, UIElement.IsEnabledProperty);
        source.IsChecked = false;
        var off = !button.IsEnabled;
        source.IsChecked = true;
        seen = Drawn.Of(held, released, bound, off, button.IsEnabled);
        button.Dispose();

        await Assert.That(seen).IsEqualTo(Drawn.Of(true, true, true, true, true));
    }

    /// <summary>Verifies a button the app switches off while its keypad is open stays off.</summary>
    /// <param name="hasCommand">Whether the button has a command, which makes switching it off close the keypad.</param>
    /// <param name="available">Whether the command is available when the app switches the button off.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true)]
    [Arguments(true, false)]
    [Arguments(false, true)]
    public async Task IsEnabled_SetToFalseWhileTheKeypadIsOpen_StaysFalse(bool hasCommand, bool available)
    {
        Drawn<bool, bool> seen = default;
        SwitchableCommand command = new();
        var button = LoadedButton(hasCommand ? command : null);
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);
        var keypad = await OpenedKeypad(earlier);

        command.Allow(available);
        button.IsEnabled = false;
        if (!hasCommand)
        {
            button.DisposeKeypad();
        }

        var closed = await UiWait.Until(keypad, () => keypad.Visibility == Visibility.Collapsed || NewKeypad(earlier) is null, UIElement.VisibilityProperty);
        command.Allow(true);
        seen = Drawn.Of(closed, button.IsEnabled);
        button.Dispose();

        await Assert.That(seen).IsEqualTo(Drawn.Of(true, false));
    }

    /// <summary>Makes a set-up button with a command, as a window would load it.</summary>
    /// <param name="command">The command.</param>
    /// <returns>The button.</returns>
    private static ProbeButton LoadedButton(ICommand? command)
    {
        var button = new ProbeButton { Minimum = 0, Maximum = Range, Command = command };
        button.BeginInit();
        button.EndInit();
        button.RaiseEvent(new(FrameworkElement.LoadedEvent));
        return button;
    }

    /// <summary>Waits for a keypad that was not open before.</summary>
    /// <param name="earlier">The keypads that were open.</param>
    /// <returns>The keypad.</returns>
    /// <exception cref="TimeoutException">No keypad opened.</exception>
    private static async Task<NumberPad> OpenedKeypad(HashSet<NumberPad> earlier)
    {
        var asked = Stopwatch.GetTimestamp();
        NumberPad? keypad;
        while ((keypad = NewKeypad(earlier)) is null)
        {
            if (Stopwatch.GetElapsedTime(asked) > TimeSpan.FromSeconds(KeypadSeconds))
            {
                throw new TimeoutException("No keypad opened.");
            }

            await Dispatcher.Yield(DispatcherPriority.Background);
        }

        return keypad;
    }

    /// <summary>A command whose availability a test changes.</summary>
    private sealed class SwitchableCommand : ICommand
    {
        /// <summary>Whether the command is available.</summary>
        private bool _allowed = true;

        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _allowed;

        /// <inheritdoc/>
        public void Execute(object? parameter)
        {
            // Only its availability matters here.
        }

        /// <summary>Changes whether the command is available.</summary>
        /// <param name="allowed">Whether it is.</param>
        internal void Allow(bool allowed)
        {
            _allowed = allowed;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
