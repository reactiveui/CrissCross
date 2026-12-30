// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the fade over generated ticks.</summary>
public sealed class ContentTransitionPropertyTests
{
    /// <summary>The largest tick drawn.</summary>
    private const int MaximumTick = 1_000;

    /// <summary>Checks the opacity is visible, never above opaque and never falls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOpacity_RisesToOpaque() =>
        await Assert.That(static () => Gen.Long[0, MaximumTick].Sample(
            static tick =>
            {
                var opacity = ContentTransition.GetOpacity(tick);
                return opacity is > 0D and <= 1D && ContentTransition.GetOpacity(tick + 1) >= opacity;
            },
            threads: 1)).ThrowsNothing();
}
