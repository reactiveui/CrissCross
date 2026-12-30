// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using ReactiveUI.Reactive;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using ReactiveUI;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks clicking, warnings and symbols of <c>CheckBoxModern</c>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Verifies clicks toggle the box and report it, unless toggling is disabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_TogglesAndReports()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 5], Gen.Bool, Drawn.Of).Sample(
                static (clicks, locked) =>
                {
                    using var box = new ProbeCheckBox { TriggerDisabled = locked };
                    List<bool> reported = [];
                    box.ValueChanged += (_, args) => reported.Add(args.Checked);
                    for (var i = 1; i <= clicks; i++)
                    {
                        box.Click();
                        var expected = !locked && int.IsOddInteger(i);
                        if (box.Checked != expected || box.IsChecked is null || reported.Count != i)
                        {
                            return false;
                        }

                        var symbol = expected ? box.CheckedSymbol : box.UncheckedSymbol;
                        if (i > 1 && !locked && box.TickText != CheckBoxModern.GetIcon(symbol))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 15,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies releasing twice is harmless.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_CanRepeat()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var managed = new ProbeCheckBox();
            managed.Dispose();
            managed.Dispose();
            using var unmanaged = new ProbeCheckBox();
            unmanaged.Release(false);
            return true;
        }
    }

    /// <summary>A disabled check box with a command stays off, and reports to nobody once its listener left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Checked_StaysOffWhileDisabledAndReportsToNoOne()
    {
        using var check = new CheckBoxModern { IsEnabled = false, Command = ReactiveCommand.Create<bool>(static _ => { }) };
        check.RaiseEvent(new(FrameworkElement.LoadedEvent));
        using var free = new CheckBoxModern();
        var seen = 0;
        free.IsChecked.Subscribe(_ => seen++).Dispose();
        free.RaiseEvent(new(FrameworkElement.LoadedEvent));
        free.Checked = true;
        await Assert.That(!check.Checked && seen <= 1).IsTrue();
    }

    /// <summary>A command that refuses is not run when the box loads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loaded_DoesNotRunARefusingCommand()
    {
        var runs = 0;
        using var check = new CheckBoxModern { Command = new RefusingCommand(() => runs++) };
        check.RaiseEvent(new(FrameworkElement.LoadedEvent));
        await Assert.That(runs == 0).IsTrue();
    }

    /// <summary>A check box that can be clicked from code.</summary>
    [DebuggerDisplay("ProbeCheckBox: {Checked}")]
    private sealed class ProbeCheckBox : CheckBoxModern
    {
        /// <summary>Clicks the box.</summary>
        internal void Click()
        {
            MouseButtonEventArgs press = new(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = PreviewMouseLeftButtonDownEvent };
            RaiseEvent(press);
        }

        /// <summary>Releases the box.</summary>
        /// <param name="disposing">True to release managed resources.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }

    /// <summary>A command that never runs.</summary>
    /// <param name="run">Run if the command is executed.</param>
    private sealed class RefusingCommand(Action run) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => false;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => run();
    }
}
