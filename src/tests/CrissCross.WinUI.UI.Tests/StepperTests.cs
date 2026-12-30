// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>Stepper</c>.</summary>
public sealed partial class StepperTests
{
    /// <summary>A step is entered only when it can be, and the commands hear about it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Steps_AreEnteredThroughTheCommands()
    {
        const string one = "one";
        var seen = string.Empty;
        List<string> run = [];
        var entered = new Recorder(run);
        StepDescriptor[] steps = [new(one, "One", new() { EnterCommand = entered }), new("two", "Two"), new("off", "Off", new() { IsEnabled = false })];
        var state = new StepperState(steps, one);
        var control = new Stepper();
        await TestWindow.Show(control, () =>
        {
            var idle = control.NextStepCommand.CanExecute(null);
            control.State = state;
            control.StepRequestedCommand = new Recorder(run);
            control.NextStepCommand.Execute(null);
            var next = control.CurrentKey;
            control.RequestStep(" ");
            control.RequestStep(null);
            control.RequestStep("off");
            control.RequestStep("absent");
            control.JumpToStepCommand.Execute(one);
            var first = control.CurrentKey;
            control.JumpToStepCommand.Execute(state.Steps[1]);
            control.JumpToStepCommand.Execute(1);
            var possible = $"{control.JumpToStepCommand.CanExecute(one)} {control.JumpToStepCommand.CanExecute(state.Steps[2])} {control.PreviousStepCommand.CanExecute(null)}";
            control.State = null;
            seen = $"{idle} {next} {first} {possible} {control.CurrentKey is null} {run.Count}";
        });

        await Assert.That(seen).IsEqualTo("False two one True False False True 4");
    }

    /// <summary>A command that records its parameters.</summary>
    /// <param name="run">The record.</param>
    private sealed class Recorder(List<string> run) : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => run.Add($"{parameter}");
    }
}
