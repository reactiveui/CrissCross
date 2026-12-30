// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Checks the value that holds the overlay of a web view.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class BrowserOverlayStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks each change sets one value and leaves the other, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables()
    {
        using var windowHost = new WindowHost<Window>("BrowserState");
        var parent = new Window();

        await Assert.That(() => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[0, MaximumSteps].Sample(
            changes =>
            {
                BrowserOverlayState state = default;
                WindowHost<Window>? held = null;
                Window? window = null;
                foreach (var (changesHost, set) in changes)
                {
                    if (changesHost)
                    {
                        held = set ? windowHost : null;
                        state = state with { WindowHost = held };
                    }
                    else
                    {
                        window = set ? parent : null;
                        state = state with { ParentWindow = window };
                    }

                    if (state != new BrowserOverlayState(held, window))
                    {
                        return false;
                    }
                }

                return true;
            },
            threads: 1)).ThrowsNothing();
    }
}
