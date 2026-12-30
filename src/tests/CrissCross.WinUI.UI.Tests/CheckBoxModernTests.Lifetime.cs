// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Windows.System;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a box that is disposed or loaded again, and a command that refuses late.</summary>
public sealed partial class CheckBoxModernTests
{
    /// <summary>Releasing only unmanaged resources leaves the published sequence alive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutManagedResources_KeepsPublishing()
    {
        using var box = new UnmanagedOnlyBox();
        var published = new List<CheckBoxResultEventArgs>();
        using var subscription = box.IsChecked.Subscribe(new Collector(published));

        box.ReleaseUnmanaged();
        _ = CheckBoxModern.HandleKey(box, VirtualKey.Space, false);

        await Assert.That($"{box.Checked} {published.Count}").IsEqualTo("True 1");
    }

    /// <summary>A box that loads twice publishes its first state once, and a disposed box publishes none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnLoaded_AgainOrDisposed_PublishesNothingMore()
    {
        using var box = new CheckBoxModern();
        var disposed = new CheckBoxModern();
        var published = new List<CheckBoxResultEventArgs>();
        using var subscription = box.IsChecked.Subscribe(new Collector(published));
        disposed.Dispose();

        box.OnLoaded(box, new());
        box.OnLoaded(box, new());
        disposed.OnLoaded(disposed, new());

        await Assert.That(published.Count).IsEqualTo(1);
    }

    /// <summary>A command that can no longer run when the box is about to run it stops the change only when the box ignores a disabled command.</summary>
    /// <param name="disabledState">What the box does for a disabled command.</param>
    /// <param name="expected">Whether the box ends up checked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(DisabledState.Ignore, false)]
    [Arguments(DisabledState.UnChecked, true)]
    public async Task HandleKey_CommandRefusesLate_FollowsTheDisabledState(DisabledState disabledState, bool expected)
    {
        var command = new OnceCommand();
        using var box = new CheckBoxModern { Command = command, DisabledState = disabledState };

        _ = CheckBoxModern.HandleKey(box, VirtualKey.Space, false);

        await Assert.That($"{box.Checked} {command.Runs}").IsEqualTo($"{expected} 0");
    }

    /// <summary>A command without a parameter of the box receives the result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandleKey_WithoutACommandParameter_SendsTheResult()
    {
        var command = new RecordingCommand(true);
        using var box = new CheckBoxModern { Command = command };

        _ = CheckBoxModern.HandleKey(box, VirtualKey.Space, false);

        await Assert.That(command.Sent[0] is CheckBoxResultEventArgs { Checked: true, UserClicked: true }).IsTrue();
    }

    /// <summary>Releases only what a finalizer would.</summary>
    private sealed partial class UnmanagedOnlyBox : CheckBoxModern
    {
        /// <summary>Disposes without the managed resources.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ReleaseUnmanaged() => Dispose(false);
    }

    /// <summary>A command that can run the first time it is asked only.</summary>
    private sealed class OnceCommand : ICommand
    {
        /// <summary>How often it was asked.</summary>
        private int _asked;

        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <summary>Gets how often it ran.</summary>
        internal int Runs { get; private set; }

        /// <inheritdoc/>
        public bool CanExecute(object? parameter)
        {
            _asked++;
            return _asked == 1;
        }

        /// <inheritdoc/>
        public void Execute(object? parameter) => Runs++;
    }
}
