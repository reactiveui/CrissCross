// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="StepTransitions"/>.</summary>
public sealed class StepTransitionsPropertyTests
{
    /// <summary>Checks a target is found exactly when it exists, is enabled and the current step lets the user go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindTarget_FollowsAvailabilityAndCanLeave() =>
        await Assert.That(static () => Gen.Select(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[1, 5], Gen.Int[0, 4], Gen.Int[0, 5], Drawn.Of)
            .Sample(static (flags, from, to) =>
            {
                var steps = new StepDescriptor[flags.Length];
                for (var i = 0; i < flags.Length; i++)
                {
                    var (enabled, canLeave) = flags[i];
                    steps[i] = new(i.ToString(CultureInfo.InvariantCulture), "Step", new() { IsEnabled = enabled, CanLeave = canLeave });
                }

                var current = from % flags.Length;
                StepperState state = new(steps);
                var target = StepTransitions.FindTarget(
                    state,
                    current.ToString(CultureInfo.InvariantCulture),
                    to.ToString(CultureInfo.InvariantCulture));
                var allowed = to < steps.Length && steps[to].IsAvailable && (to == current || steps[current].CanLeave);
                return allowed ? ReferenceEquals(target, steps[to]) : target is null;
            })).ThrowsNothing();

    /// <summary>Checks choosing stores a key exactly when there is a target step, and the key is that step's.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_StoresTheTargetKeyOrNothing() =>
        await Assert.That(static () => Gen.Select(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[1, 5], Gen.Int[0, 4], Gen.Int[0, 5], Drawn.Of)
            .Sample(static (flags, from, to) =>
            {
                var steps = new StepDescriptor[flags.Length];
                for (var i = 0; i < flags.Length; i++)
                {
                    var (enabled, canLeave) = flags[i];
                    steps[i] = new(i.ToString(CultureInfo.InvariantCulture), "Step", new() { IsEnabled = enabled, CanLeave = canLeave });
                }

                StepperState state = new(steps);
                var current = (from % flags.Length).ToString(CultureInfo.InvariantCulture);
                var asked = to.ToString(CultureInfo.InvariantCulture);
                List<string> stored = [];
                StepTransitions.Choose(state, current, asked, stored.Add, null);
                return StepTransitions.FindTarget(state, current, asked) is { } target
                    ? stored.Count == 1 && stored[0] == target.Key
                    : stored.Count == 0;
            })).ThrowsNothing();
}
