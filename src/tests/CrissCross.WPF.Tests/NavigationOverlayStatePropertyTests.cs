// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using TUnit.Core.Executors;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
#else
using CrissCross.WPF;
#endif

namespace CrissCross.WPF.Tests;

/// <summary>Checks the value that holds the overlay of a navigation web view.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class NavigationOverlayStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 10;

    /// <summary>Checks the value holds the latest overlay and never changes an earlier copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepEarlierCopies()
    {
        using var windowHost = new WindowHost<NavigationWindow>("OverlayState");

        await Assert.That(() => Gen.Bool.Array[0, MaximumSteps].Sample(
            changes =>
            {
                NavigationOverlayState state = default;
                WindowHost<NavigationWindow>? held = null;
                foreach (var change in changes)
                {
                    var earlier = state;
                    var next = change ? windowHost : null;
                    state = state with { WindowHost = next };
                    if (!ReferenceEquals(earlier.WindowHost, held) || state != new NavigationOverlayState(next))
                    {
                        return false;
                    }

                    held = next;
                }

                return true;
            },
            threads: 1)).ThrowsNothing();
    }
}
