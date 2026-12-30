// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Mouse = System.Windows.Input.Mouse;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Mouse = System.Windows.Input.Mouse;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>CheckBoxModern</c> follows its command, the pointer and being enabled.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Verifies a click and the pointer do nothing while the command refuses, and work while it allows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Input_FollowsTheCommand()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (allowed, enabled) =>
                {
                    SwitchedCommand command = new() { Allowed = allowed };
                    using var box = new CheckBoxModern { Command = command, IsEnabled = enabled };
                    var before = box.CheckBackground;
                    box.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseEnterEvent });
                    var hovered = !ReferenceEquals(box.CheckBackground, before);
                    box.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseLeaveEvent });
                    var left = ReferenceEquals(box.CheckBackground, Brushes.White);
                    box.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseLeftButtonDownEvent });
                    var works = allowed && enabled;
                    return hovered == works
                        && (!works || left)
                        && box.Checked == allowed
                        && command.Runs == (allowed ? 1 : 0);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a loaded box greys and clears as its command changes its answer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loaded_FollowsTheCommandsAnswer()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            SwitchedCommand command = new() { Allowed = false };
            using var box = new CheckBoxModern { Command = command, DisabledState = DisabledState.Ignore };
            List<bool> reported = [];
            using var watching = box.IsChecked.Subscribe(args => reported.Add(args.Checked));
            box.RaiseEvent(new(FrameworkElement.LoadedEvent));
            if (!await UiWait.Until(box, () => IsGrey(box), CheckBoxModern.CheckBackgroundProperty))
            {
                return false;
            }

            command.Change(true);
            var cleared = await UiWait.Until(box, () => !IsGrey(box), CheckBoxModern.CheckBackgroundProperty);
            box.IsEnabled = false;
            var greyed = await UiWait.Until(box, () => IsGrey(box), CheckBoxModern.CheckBackgroundProperty);
            box.IsEnabled = true;
            var restored = await UiWait.Until(box, () => !IsGrey(box), CheckBoxModern.CheckBackgroundProperty);
            return cleared && greyed && restored && reported is [false];
        }
    }

    /// <summary>Verifies a box loaded again and again asks its command once for each change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loaded_AgainAndAgainFollowsTheCommandOnce()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 6].Sample(
                static loads =>
                {
                    SwitchedCommand command = new() { Allowed = true };
                    var box = new CheckBoxModern { Command = command, DisabledState = DisabledState.Ignore };
                    for (var i = 0; i < loads; i++)
                    {
                        box.RaiseEvent(new(FrameworkElement.LoadedEvent));
                        box.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                    }

                    var asked = command.Asked;
                    command.Change(false);
                    var onAnswer = command.Asked - asked;
                    command.Change(true);

                    asked = command.Asked;
                    box.IsEnabled = false;
                    box.IsEnabled = true;
                    var onEnabled = command.Asked - asked;

                    box.Dispose();
                    asked = command.Asked;
                    command.Change(false);

                    // Being enabled again asks nothing: the answer comes from the change itself.
                    return onAnswer == 1 && onEnabled == 0 && command.Asked == asked;
                },
                iter: 12,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a box disabled for long enough takes its disabled state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Disabled_TakesItsDisabledState()
    {
        using var box = new CheckBoxModern { DisabledState = DisabledState.Checked };
        box.RaiseEvent(new(FrameworkElement.LoadedEvent));
        box.IsEnabled = false;
        await Assert.That(await UiWait.Until(box, () => box.Checked, CheckBoxModern.CheckedProperty)).IsTrue();
    }

    /// <summary>A check box whose command cannot run, or that is disabled, ignores the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerEnter_WhileItCannotAct_IsIgnored()
    {
        var command = new Gate();
        var box = new CheckBoxModern { Command = command };
        box.RaiseEvent(new(FrameworkElement.LoadedEvent));
        command.Raise();
        Enter(box);
        box.IsEnabled = false;
        command.Allow = true;
        command.Raise();
        Enter(box);
        box.IsEnabled = true;
        Enter(box);
        var plain = new CheckBoxModern();
        plain.RaiseEvent(new(FrameworkElement.LoadedEvent));
        Enter(plain);
        await Assert.That(box.IsEnabled && plain.IsEnabled).IsTrue();
    }

    /// <summary>Reports whether the indicator has the disabled fill.</summary>
    /// <param name="box">The check box.</param>
    /// <returns>True if the fill is not white.</returns>
    private static bool IsGrey(CheckBoxModern box) => box.CheckBackground is SolidColorBrush brush && brush.Color != Colors.White;

    /// <summary>Moves the pointer onto an element.</summary>
    /// <param name="element">The element.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Enter(UIElement element) =>
        element.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseEnterEvent });

    /// <summary>A command whose answer a test can change.</summary>
    private sealed class SwitchedCommand : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets or sets a value indicating whether the command can run.</summary>
        internal bool Allowed { get; set; }

        /// <summary>Gets how often the command ran.</summary>
        internal int Runs { get; private set; }

        /// <summary>Gets how often the command was asked whether it can run.</summary>
        internal int Asked { get; private set; }

        /// <inheritdoc/>
        public bool CanExecute(object? parameter)
        {
            Asked++;
            return Allowed;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => Runs++;

        /// <summary>Changes the answer and says so.</summary>
        /// <param name="allowed">The new answer.</param>
        internal void Change(bool allowed)
        {
            Allowed = allowed;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>A command that runs only when allowed.</summary>
    private sealed class Gate : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets or sets a value indicating whether the command can run.</summary>
        internal bool Allow { get; set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => Allow;

        /// <inheritdoc/>
        public void Execute(object? parameter)
        {
        }

        /// <summary>Says that whether the command can run has changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Raise() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
