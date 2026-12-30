// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the fade that both navigation hosts and the transitioning control use.</summary>
public sealed class ContentTransitionTests
{
    /// <summary>The last tick of a transition.</summary>
    private const long LastTick = 12;

    /// <summary>Checks the fade ends fully visible and stays there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOpacity_LastTickAndLater_IsOpaque()
    {
        await Assert.That(ContentTransition.GetOpacity(LastTick)).IsEqualTo(1D);
        await Assert.That(ContentTransition.GetOpacity(LastTick + 1)).IsEqualTo(1D);
    }

    /// <summary>Checks the fade starts barely visible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOpacity_FirstTick_IsOneStep() =>
        await Assert.That(ContentTransition.GetOpacity(0)).IsEqualTo(1D / (LastTick + 1));
}
