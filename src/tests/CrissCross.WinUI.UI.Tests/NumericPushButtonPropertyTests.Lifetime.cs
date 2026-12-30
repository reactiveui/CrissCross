// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using NumericPushButton = CrissCross.Reactive.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumericPushButton = CrissCross.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks when the keypad of a <c>NumericPushButton</c> opens and closes.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>A click opens the keypad.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_OpensTheKeypad()
    {
        using var button = new NumericPushButton();
        var seen = string.Empty;

        await TestWindow.Show(button, async () =>
        {
            Click.On(button);
            var opened = await TestWindow.WaitUntil(() => !button.IsEnabled);
            var popups = VisualTreeHelper.GetOpenPopupsForXamlRoot(button.XamlRoot).Count;
            button.DisposeKeypad();
            seen = $"{opened} {popups}";
        });

        await Assert.That(seen).IsEqualTo("True 1");
    }

    /// <summary>A button that released only unmanaged resources opens no keypad and publishes no more values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutManagedResources_StopsOpeningAndPublishing()
    {
        using var button = new UnmanagedOnlyButton { Maximum = Limit };
        List<double> published = [];
        using var subscription = button.ValueDoubleObservable.Subscribe(change => published.Add(change.Value));
        var before = published.Count;

        button.ReleaseUnmanaged();
        ((ICommand)button.ShowKeypad).Execute(null);
        button.Value = 1D;

        await Assert.That($"{button.IsEnabled} {published.Count - before}").IsEqualTo("True 0");
    }

    /// <summary>A keypad closes when the command of its button can no longer run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsEnabled_CommandNoLongerAvailable_ClosesTheKeypad()
    {
        using var button = new NumericPushButton();
        var command = new SwitchCommand();
        var closed = false;

        await TestWindow.Show(button, async () =>
        {
            button.Command = command;
            ((ICommand)button.ShowKeypad).Execute(null);
            button.IsEnabled = true;
            command.TurnOff();
            closed = await TestWindow.WaitUntil(() => VisualTreeHelper.GetOpenPopupsForXamlRoot(button.XamlRoot).Count == 0);
        });

        await Assert.That(closed).IsTrue();
    }

    /// <summary>A button without a keypad or without a command stays as it is when it is disabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsEnabled_DisabledWithoutAKeypad_OpensNothing()
    {
        using var button = new NumericPushButton { Command = new SwitchCommand() };

        button.IsEnabled = false;

        await Assert.That(button.IsEnabled).IsFalse();
    }

    /// <summary>Releases only what a finalizer would.</summary>
    private sealed partial class UnmanagedOnlyButton : NumericPushButton
    {
        /// <summary>Disposes without the managed resources.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ReleaseUnmanaged() => Dispose(false);
    }

    /// <summary>A command that can be turned off.</summary>
    private sealed class SwitchCommand : ICommand
    {
        /// <summary>Whether the command can run.</summary>
        private bool _isOn = true;

        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _isOn;

        /// <inheritdoc/>
        public void Execute(object? parameter)
        {
            // Running it does nothing.
        }

        /// <summary>Stops the command from running and says so.</summary>
        internal void TurnOff()
        {
            _isOn = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
