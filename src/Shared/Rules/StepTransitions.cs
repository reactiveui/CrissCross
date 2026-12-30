// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.ControlRules;

/// <summary>Holds the rules the steppers follow when they move from one step to another.</summary>
internal static class StepTransitions
{
    /// <summary>Makes the previous and next step commands of a stepper.</summary>
    /// <param name="state">Reads the stepper state.</param>
    /// <param name="request">Asks for the step with a key.</param>
    /// <returns>The two commands. Each runs only when the state has a step that way.</returns>
    internal static StepperCommands CreateCommands(Func<StepperState?> state, Action<string?> request) =>
        new(
            new(() => request(KeyAt(state()!, -1)), () => state() is { CanGoPrevious: true }),
            new(() => request(KeyAt(state()!, 1)), () => state() is { CanGoNext: true }));

    /// <summary>Moves to the requested step when it can be moved to: stores its key, runs the step commands, then tells the caller.</summary>
    /// <param name="state">The stepper state.</param>
    /// <param name="currentKey">The key of the step the control shows.</param>
    /// <param name="requestedKey">The key asked for.</param>
    /// <param name="store">Stores the key of the new step.</param>
    /// <param name="requested">The command told about the move.</param>
    internal static void Choose(StepperState? state, string? currentKey, string? requestedKey, Action<string> store, ICommand? requested)
    {
        var target = FindTarget(state, currentKey, requestedKey);
        if (target is null)
        {
            return;
        }

        var current = FindCurrent(state!, currentKey);
        store(target.Key);
        Run(current, target);
        _ = CommandExecution.TryExecute(requested, target.Key);
    }

    /// <summary>Finds the step a user is on.</summary>
    /// <param name="state">The stepper state.</param>
    /// <param name="currentKey">The key the control shows as current, which may be ahead of the state.</param>
    /// <returns>The step with that key, or else the current step of the state.</returns>
    internal static StepDescriptor? FindCurrent(StepperState state, string? currentKey) =>
        (currentKey is null ? null : state.GetStep(currentKey)) ?? state.CurrentStep;

    /// <summary>Finds the step a request leads to.</summary>
    /// <param name="state">The stepper state, or null when none is set.</param>
    /// <param name="currentKey">The key the control shows as current.</param>
    /// <param name="requestedKey">The requested step key. Spaces around it are ignored.</param>
    /// <returns>The step, or null when it is unknown or unavailable, or the current step may not be left.</returns>
    internal static StepDescriptor? FindTarget(StepperState? state, string? currentKey, string? requestedKey)
    {
        var key = (requestedKey ?? string.Empty).Trim();
        if (state is null || key.Length == 0)
        {
            return null;
        }

        var target = state.GetStep(key);
        if (target?.IsAvailable != true)
        {
            return null;
        }

        var current = FindCurrent(state, currentKey);
        return current is null || ReferenceEquals(current, target) || current.CanLeave ? target : null;
    }

    /// <summary>Runs the leave command of the current step and the enter command of the target step.</summary>
    /// <param name="current">The step being left, or null when there is none.</param>
    /// <param name="target">The step being entered. A request for the current step does not leave it.</param>
    internal static void Run(StepDescriptor? current, StepDescriptor target)
    {
        if (current is not null && !ReferenceEquals(current, target))
        {
            _ = CommandExecution.TryExecute(current.LeaveCommand, current);
        }

        _ = CommandExecution.TryExecute(target.EnterCommand, target);
    }

    /// <summary>Gets the key of the step a number of places from the current one.</summary>
    /// <param name="state">The stepper state.</param>
    /// <param name="offset">The number of places.</param>
    /// <returns>The key.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string KeyAt(StepperState state, int offset) => state.Steps[state.CurrentIndex + offset].Key;
}
