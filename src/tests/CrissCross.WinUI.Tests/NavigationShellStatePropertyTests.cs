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

/// <summary>Checks the value that holds the registration state of a shell.</summary>
public sealed class NavigationShellStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks each change sets one value and leaves the other, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[0, MaximumSteps].Sample(static changes =>
        {
            NavigationShellState state = default;
            var isRegistered = false;
            var isDisposed = false;
            foreach (var (changesRegistration, set) in changes)
            {
                if (changesRegistration)
                {
                    isRegistered = set;
                    state = state with { IsRegistered = set };
                }
                else
                {
                    isDisposed = set;
                    state = state with { IsDisposed = set };
                }

                if (state != new NavigationShellState(isRegistered, isDisposed))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();
}
