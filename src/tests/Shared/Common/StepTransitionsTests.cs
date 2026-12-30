// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="StepTransitions"/>.</summary>
public sealed class StepTransitionsTests
{
    /// <summary>The key of the first step.</summary>
    private const string First = "first";

    /// <summary>The title of the first step.</summary>
    private const string FirstTitle = "First";

    /// <summary>The key of the second step.</summary>
    private const string Second = "second";

    /// <summary>The title of the second step.</summary>
    private const string SecondTitle = "Second";

    /// <summary>Checks a step that may not be left holds the user on it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindTarget_FromAStepThatMayNotBeLeft_AllowsOnlyThatStep()
    {
        StepDescriptor first = new(First, FirstTitle, new() { CanLeave = false });
        StepDescriptor second = new(Second, SecondTitle);
        StepperState state = new(new[] { first, second }, First);

        await Assert.That(StepTransitions.FindTarget(state, First, Second)).IsNull();
        await Assert.That(StepTransitions.FindTarget(state, First, " first ")).IsSameReferenceAs(first);
    }

    /// <summary>Checks requests that name no step lead nowhere.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindTarget_WithNoStepToGoTo_GivesNothing()
    {
        StepperState state = new(new[] { new StepDescriptor(First, FirstTitle) });

        await Assert.That(StepTransitions.FindTarget(null, null, First)).IsNull();
        await Assert.That(StepTransitions.FindTarget(state, null, null)).IsNull();
        await Assert.That(StepTransitions.FindTarget(state, null, "other")).IsNull();
    }

    /// <summary>Checks a move leaves the old step and enters the new one, and staying only enters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Run_LeavesOnlyADifferentStep()
    {
        RuleCommand leave = new(static _ => true);
        RuleCommand enter = new(static _ => true);
        StepDescriptor first = new(First, FirstTitle, new() { LeaveCommand = leave });
        StepDescriptor second = new(Second, SecondTitle, new() { EnterCommand = enter });

        StepTransitions.Run(first, second);
        StepTransitions.Run(second, second);
        StepTransitions.Run(null, first);

        await Assert.That(leave.Runs.Count).IsEqualTo(1);
        await Assert.That(enter.Runs.Count).IsEqualTo(1 + 1);
    }

    /// <summary>Checks a chosen step is stored, then entered, then reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_AnAvailableStep_StoresEntersAndReports()
    {
        List<string> calls = [];
        RuleCommand enter = new(_ =>
        {
            calls.Add("enter");
            return true;
        });
        RuleCommand requested = new(static _ => true);
        StepperState state = new(new StepDescriptor[] { new(First, FirstTitle), new(Second, SecondTitle, new() { EnterCommand = enter }) }, First);

        StepTransitions.Choose(state, First, Second, calls.Add, requested);

        await Assert.That(string.Join(';', calls)).IsEqualTo("second;enter");
        await Assert.That(requested.Runs.Count).IsEqualTo(1);
        await Assert.That(requested.Runs[0]).IsEqualTo(Second);
    }

    /// <summary>Checks a step that cannot be chosen changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_AnUnknownStep_DoesNothing()
    {
        List<string> calls = [];
        RuleCommand requested = new(static _ => true);

        StepTransitions.Choose(null, null, First, calls.Add, requested);
        StepTransitions.Choose(new(new StepDescriptor[] { new(First, FirstTitle) }), First, "other", calls.Add, requested);

        await Assert.That(calls).IsEmpty();
        await Assert.That(requested.Runs.Count).IsEqualTo(0);
    }

    /// <summary>Checks the previous and next commands ask for the neighbouring steps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCommands_AskForTheNeighbours()
    {
        List<string?> asked = [];
        StepperState state = new(new StepDescriptor[] { new(First, FirstTitle), new(Second, SecondTitle), new("third", "Third") }, Second);
        var (previous, next) = StepTransitions.CreateCommands(() => state, asked.Add);

        previous.Execute(null);
        next.Execute(null);

        await Assert.That(string.Join(';', asked)).IsEqualTo("first;third");
    }

    /// <summary>Checks neither command can run without a state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCommands_WithoutAState_CannotRun()
    {
        var (previous, next) = StepTransitions.CreateCommands(static () => null, static _ => { });

        await Assert.That(previous.CanExecute(null)).IsFalse();
        await Assert.That(next.CanExecute(null)).IsFalse();
    }
}
