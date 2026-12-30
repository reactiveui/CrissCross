// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ThumbRate</c>.</summary>
public sealed partial class ThumbRatePropertyTests
{
    /// <summary>The most presses tried.</summary>
    private const int MostPresses = 8;

    /// <summary>Checks each thumb chooses its side, and a second press takes the choice back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ThumbUpAndThumbDown_ToggleTheirChoice() =>
        await Assert.That(static () => Gen.Bool.Array[1, MostPresses].Sample(
            static presses =>
            {
                ThumbRate rate = new();
                var expected = ThumbRateState.None;
                foreach (var up in presses)
                {
                    var side = up ? ThumbRateState.Liked : ThumbRateState.Disliked;
                    expected = expected == side ? ThumbRateState.None : side;
                    if (up)
                    {
                        rate.ThumbUp();
                    }
                    else
                    {
                        rate.ThumbDown();
                    }

                    if (rate.State != expected)
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
