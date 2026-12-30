// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the stepper shows each step and only moves where its state allows.</summary>
public sealed class StepperPropertyTests
{
    /// <summary>Gets a generator of step settings.</summary>
    private static readonly Gen<StepSpec[]> _steps =
        Gen.Select(
            Gen.Enum<StepStatus>(),
            Gen.Int[0, 4].Select(static draw => draw != 0),
            Gen.Bool,
            Gen.Bool,
            static (status, enabled, leave, optional) => new StepSpec(status, enabled, leave, optional)).Array[0, 4];

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new StepperState([new(word, word)], word)));
        var checks = BindablePropertyCheck.Holds(states, StepperControl.StepperStateProperty, static (StepperControl c) => c.StepperState, static (c, v) => c.StepperState = v)
            + BindablePropertyCheck.Holds(Commands, StepperControl.StepCommandProperty, static (StepperControl c) => c.StepCommand, static (c, v) => c.StepCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the buttons emit the neighbouring or final step exactly when the state allows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_EmitOnlyAllowedSteps()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_steps, Gen.Int[0, 3], Gen.Bool, Drawn.Of), static input =>
        {
            var (settings, current, allowed) = input;
            var enter = new RecordingCommand { Allowed = allowed };
            var leave = new RecordingCommand { Allowed = allowed };
            var chosen = new RecordingCommand { Allowed = allowed };
            var steps = new List<StepDescriptor>(settings.Length);
            foreach (var (status, enabled, canLeave, optional) in settings)
            {
                steps.Add(new(
                    $"s{steps.Count}",
                    $"Step {steps.Count}",
                    new() { Status = status, IsEnabled = enabled, CanLeave = canLeave, IsOptional = optional, EnterCommand = enter, LeaveCommand = leave }));
            }

            var state = new StepperState(steps, $"s{current}");
            var control = new StepperControl { StepperState = state, StepCommand = chosen };
            var buttons = Find<Button>(control);
            var canPrevious = buttons[0].IsEnabled == state.CanGoPrevious;
            var canNext = buttons[1].IsEnabled == state.CanGoNext;
            var canFinish = buttons[2].IsEnabled == state.CanFinish;
            var expected = new List<object?>();
            if (state.CanGoPrevious)
            {
                expected.Add(steps[state.CurrentIndex - 1]);
            }

            if (state.CanGoNext)
            {
                expected.Add(steps[state.CurrentIndex + 1]);
            }

            if (state.CanFinish)
            {
                expected.Add(state.CurrentStep);
            }

            foreach (var button in buttons)
            {
                button.Command.Execute(null);
            }

            var emitted = allowed ? expected : [];
            var labels = LabelTexts(control);
            return canPrevious
                && canNext
                && canFinish
                && SameItems(chosen.Executed, emitted)
                && SameItems(enter.Executed, emitted)

                // Finishing stays on the same step, so it leaves nothing.
                && leave.Executed.Count == emitted.Count - (allowed && state.CanFinish ? 1 : 0)
                && labels[0] == state.ProgressText
                && steps.TrueForAll(step => labels.Contains(step.DisplayTitle))
                && SemanticProperties.GetDescription(control) == state.ProgressText
                && ReferenceEquals(control.StepCommand, chosen);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks moving works without any commands.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_WithoutCommands_AreSafe()
    {
        var control = new StepperControl { StepperState = new([new("a", "A"), new("b", "B")], "a") };
        var next = Find<Button>(control)[1];
        next.Command.Execute(null);

        await Assert.That(next.IsEnabled).IsTrue();
        await Assert.That(control.StepperState!.CurrentStep!.Key).IsEqualTo("a");
    }

    /// <summary>Checks a stepper without a state has no steps and does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StepperState_Null_DoesNothing()
    {
        var command = new RecordingCommand();
        var control = new StepperControl { StepCommand = command };
        control.StepperState = new([new("a", "A")]);
        control.StepperState = null;
        foreach (var button in Find<Button>(control))
        {
            button.Command.Execute(null);
        }

        await Assert.That(command.Executed).IsEmpty();
        await Assert.That(SemanticProperties.GetDescription(control)).IsEqualTo("No steps");
    }

    /// <summary>Checks the rows follow each new state, whether it has more steps, fewer or different ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StepperState_Replaced_ShowsOnlyTheNewSteps()
    {
        var control = new StepperControl { StepperState = new([new("a", "A"), new("b", "B")], "a") };
        control.StepperState = new([new("c", "C"), new("d", "D"), new("e", "E")], "d");

        await Assert.That(string.Join(',', LabelTexts(control))).EndsWith(",\u25CB,C,\u25CF,D,\u25CB,E");

        control.StepperState = new([new("f", "F")], "f");

        await Assert.That(string.Join(',', LabelTexts(control))).EndsWith(",\u25CF,F");
        await Assert.That(string.Join(',', LabelTexts(control))).DoesNotContain("E");
    }

    /// <summary>Checks each status has its glyph and color, and only other statuses mark the current step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StatusPresentation_MatchesTheStatus()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Enum<StepStatus>(), Gen.Bool, Drawn.Of), static input =>
        {
            var (status, current) = input;
            var glyph = status switch
            {
                StepStatus.Completed => "\u2713",
                StepStatus.Skipped => "\u2212",
                StepStatus.Warning => "!",
                StepStatus.Error => "\u00D7",
                _ => current ? "\u25CF" : "\u25CB",
            };
            var resource = status switch
            {
                StepStatus.Completed => "CrissCrossSuccessColor",
                StepStatus.Warning => "CrissCrossCautionColor",
                StepStatus.Error => "CrissCrossDangerColor",
                _ => current ? "CrissCrossAccentColor" : "CrissCrossMutedTextColor",
            };
            return StepperControl.GetStatusGlyph(status, current) == glyph && StepperControl.GetStatusResource(status, current) == resource;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
