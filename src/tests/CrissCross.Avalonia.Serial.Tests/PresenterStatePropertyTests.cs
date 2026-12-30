// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the value that holds the presenters of a transitioning control.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class PresenterStatePropertyTests
{
    /// <summary>The number of values a change can touch.</summary>
    private const int Members = 3;

    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 30;

    /// <summary>Checks each change sets one value and leaves the others, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables()
    {
        var steps = Gen.Select(Gen.Int[0, Members - 1], Gen.Bool, Drawn.Of).Array[0, MaximumSteps];
        var first = new ContentPresenter();
        var second = new ContentPresenter();

        await Assert.That(() => steps.Sample(
            changes =>
            {
                PresenterState state = default;
                ContentPresenter? primary = null;
                ContentPresenter? secondary = null;
                var isPrimaryVisible = false;
                foreach (var (member, set) in changes)
                {
                    switch (member)
                    {
                        case 0:
                        {
                            primary = set ? first : null;
                            state = state with { Primary = primary };
                            break;
                        }

                        case 1:
                        {
                            secondary = set ? second : null;
                            state = state with { Secondary = secondary };
                            break;
                        }

                        default:
                        {
                            isPrimaryVisible = set;
                            state = state with { IsPrimaryVisible = set };
                            break;
                        }
                    }

                    if (state != new PresenterState(primary, secondary, isPrimaryVisible))
                    {
                        return false;
                    }
                }

                return true;
            },
            threads: 1)).ThrowsNothing();
    }
}
