// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI;
#else
using CrissCross.WinUI;
#endif

namespace CrissCross.WinUI.Tests;

/// <summary>Checks the value that records whether the address is following the browser.</summary>
public sealed class BrowserFollowStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 10;

    /// <summary>Checks the value holds the latest change and never changes an earlier copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepEarlierCopies() =>
        await Assert.That(static () => Gen.Bool.Array[0, MaximumSteps].Sample(static changes =>
        {
            BrowserFollowState state = default;
            var isFollowing = false;
            foreach (var change in changes)
            {
                var earlier = state;
                state = state with { IsFollowingBrowser = change };
                if (earlier.IsFollowingBrowser != isFollowing || state != new BrowserFollowState(change))
                {
                    return false;
                }

                isFollowing = change;
            }

            return true;
        })).ThrowsNothing();
}
