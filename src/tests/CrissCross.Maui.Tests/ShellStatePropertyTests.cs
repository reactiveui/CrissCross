// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

namespace CrissCross.Maui.Tests;

/// <summary>Checks the value that records whether a shell is moving its page stack.</summary>
public sealed class ShellStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks the value holds the latest change and never changes an earlier copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepEarlierCopies() =>
        await Assert.That(static () => Gen.Bool.Array[0, MaximumSteps].Sample(static changes =>
        {
            ShellState state = default;
            var navigating = false;
            foreach (var change in changes)
            {
                var earlier = state;
                state = state with { IsHostNavigating = change };
                if (earlier.IsHostNavigating != navigating || state != new ShellState(change))
                {
                    return false;
                }

                navigating = change;
            }

            return true;
        })).ThrowsNothing();
}
