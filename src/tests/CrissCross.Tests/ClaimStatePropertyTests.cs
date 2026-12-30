// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the value that holds a published request until an engine takes it.</summary>
public sealed class ClaimStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 10;

    /// <summary>Checks a claim holds the latest request and never changes an earlier copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepEarlierCopies()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool.Array[0, MaximumSteps], static changes =>
        {
            using var viewModel = new RecordingViewModel("claim");
            using var view = new RecordingView();
            var request = new RoutedNavigationEngine.Request(new(viewModel, view), null, NavigationType.New, null, false);
            RoutedNavigationEngine.ClaimState state = default;
            RoutedNavigationEngine.Request? held = null;
            foreach (var change in changes)
            {
                var earlier = state;
                RoutedNavigationEngine.Request? next = change ? request : null;
                state = state with { Unclaimed = next };
                if (earlier.Unclaimed != held || state.Unclaimed != next)
                {
                    return false;
                }

                held = next;
            }

            return state == new RoutedNavigationEngine.ClaimState(held);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
