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

/// <summary>Checks the value that holds the activation and close state of a window.</summary>
/// <remarks>A close request only comes from a native window, so these sequences leave it empty.</remarks>
public sealed class NavigationWindowStatePropertyTests
{
    /// <summary>The number of flags a change can touch.</summary>
    private const int Members = 3;

    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 30;

    /// <summary>Checks each change sets one value and leaves the others, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables()
    {
        var steps = Gen.Select(Gen.Int[0, Members - 1], Gen.Bool, Drawn.Of).Array[0, MaximumSteps];

        await Assert.That(() => steps.Sample(static changes =>
        {
            NavigationWindowState state = default;
            var isActive = false;
            var isClosed = false;
            var isDisposed = false;
            foreach (var (member, set) in changes)
            {
                switch (member)
                {
                    case 0:
                    {
                        isActive = set;
                        state = state with { IsActive = set };
                        break;
                    }

                    case 1:
                    {
                        isClosed = set;
                        state = state with { IsClosed = set };
                        break;
                    }

                    default:
                    {
                        isDisposed = set;
                        state = state with { IsDisposed = set };
                        break;
                    }
                }

                if (state != new NavigationWindowState(null, isActive, isClosed, isDisposed))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();
    }

    /// <summary>Checks no change of a flag makes up a close request, which only a native window gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseRequest_StaysEmptyThroughEveryChangeOfAFlag()
    {
        var flags = Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of);

        await Assert.That(() => flags.Sample(static (isActive, isClosed, isDisposed) =>
        {
            var state = default(NavigationWindowState) with { IsActive = isActive, IsClosed = isClosed, IsDisposed = isDisposed };
            return state.CloseRequest is null && state with { CloseRequest = null } == state;
        })).ThrowsNothing();
    }
}
