// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;
#if REACTIVE_SHIM
using CheckBoxModern = CrissCross.Reactive.WinUI.UI.Controls.CheckBoxModern;
using CheckBoxResultEventArgs = CrissCross.Reactive.WinUI.UI.Controls.CheckBoxResultEventArgs;
using DisabledState = CrissCross.Reactive.WinUI.UI.Controls.DisabledState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CheckBoxModern = CrissCross.WinUI.UI.Controls.CheckBoxModern;
using CheckBoxResultEventArgs = CrissCross.WinUI.UI.Controls.CheckBoxResultEventArgs;
using DisabledState = CrissCross.WinUI.UI.Controls.DisabledState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>CheckBoxModern</c>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>The boxes drawn, one for each disabled state on average.</summary>
    private const int BothStates = 2;

    /// <summary>The longest wait for a disabled box to report.</summary>
    private static readonly TimeSpan ReportTimeout = TimeSpan.FromMinutes(2);

    /// <summary>A disabled box reports the value of its disabled state once, to the event and to observers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueChangedAndIsChecked_ReportTheDisabledValue() =>
        await Assert.That(await UiProperty.EachAsync(
            Gen.Bool,
            BothStates,
            static async ticked =>
            {
                var box = new CheckBoxModern { DisabledState = ticked ? DisabledState.Checked : DisabledState.UnChecked, Checked = !ticked };
                var raised = new TaskCompletionSource<CheckBoxResultEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);
                List<bool> observed = [];
                var matched = false;
                await TestWindow.Show(box, async () =>
                {
                    using var subscription = box.IsChecked.Subscribe(args => observed.Add(args.Checked));
                    box.ValueChanged += (_, args) => raised.TrySetResult(args);
                    box.IsEnabled = false;
                    var seen = await raised.Task.WaitAsync(ReportTimeout);
                    matched = !seen.UserClicked && seen.Checked == ticked && box.Checked == ticked;
                });
                return matched && observed.Count > 0 && observed[^1] == ticked;
            })).IsTrue();

    /// <summary>Disposing any number of times stops the box listening to its command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_StopsListeningToTheCommand() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CountingCommand(),
            Gen.Int[1, 3],
            static (command, times) =>
            {
                var box = new CheckBoxModern { Command = command };
                for (var index = 0; index < times; index++)
                {
                    box.Dispose();
                }

                return command.Listeners == 0;
            })).IsTrue();

    /// <summary>A command that counts who listens to it.</summary>
    private sealed class CountingCommand : Microsoft.UI.Xaml.DependencyObject, ICommand
    {
        /// <summary>The handlers that listen.</summary>
        private readonly List<EventHandler?> _handlers = [];

        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add => _handlers.Add(value);
            remove => _handlers.Remove(value);
        }

        /// <summary>Gets the number of listeners.</summary>
        internal int Listeners => _handlers.Count;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        public void Execute(object? parameter)
        {
        }
    }
}
