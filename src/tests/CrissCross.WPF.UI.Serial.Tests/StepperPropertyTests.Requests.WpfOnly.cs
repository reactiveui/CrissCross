// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks which requests to move to a step are obeyed.</summary>
public sealed class StepperPropertyTests
{
    /// <summary>The key of the only step.</summary>
    private const string Key = "one";

    /// <summary>Verifies only a request for an available step moves, whether it names the step or passes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task JumpToStep_MovesOnlyToAStepThatExists()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            StepDescriptor step = new(Key, "One");
            object?[] requests = [null, 1, string.Empty, "  ", "two", Key, $" {Key} ", step];
            Gen.Select(Gen.Int[0, requests.Length - 1], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                (index, described, watched) =>
                {
                    var request = requests[index];
                    var stepper = new Stepper { State = described ? new StepperState([step]) : null };
                    stepper.CurrentKey = null;
                    var changes = 0;
                    if (watched)
                    {
                        stepper.JumpToStepCommand.CanExecuteChanged += (_, _) => changes++;
                    }

                    var offered = stepper.JumpToStepCommand.CanExecute(request);
                    stepper.JumpToStepCommand.Execute(request);
                    var moves = described && (ReferenceEquals(request, step) || (request is string text && text.Trim() == Key));
                    return offered == request is string or StepDescriptor
                        && stepper.CurrentKey == (moves ? Key : null)
                        && changes == (watched ? 1 : 0);
                },
                iter: 60,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a step that refuses to be entered still becomes current.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequestStep_AsksTheStepsOwnCommandFirst() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Stepper(),
            Gen.Bool,
            static (stepper, allowed) =>
            {
                var command = new RecordingCommand(allowed);
                stepper.State = new([new(Key, "One", new() { EnterCommand = command })]);
                stepper.RequestStep(null);
                stepper.RequestStep(Key);
                return command.Sent.Count == (allowed ? 1 : 0) && stepper.CurrentKey == Key;
            })).IsTrue();
}
