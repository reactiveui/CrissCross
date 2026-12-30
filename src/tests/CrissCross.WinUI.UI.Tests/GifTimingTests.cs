// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using GifPosition = CrissCross.Reactive.WinUI.UI.Controls.GifPosition;
using GifTiming = CrissCross.Reactive.WinUI.UI.Controls.GifTiming;
#else
using GifPosition = CrissCross.WinUI.UI.Controls.GifPosition;
using GifTiming = CrissCross.WinUI.UI.Controls.GifTiming;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>GifTiming</c>.</summary>
public sealed class GifTimingTests
{
    /// <summary>The number of frames of the animation.</summary>
    private const int Frames = 3;

    /// <summary>How long each frame is shown.</summary>
    private static readonly TimeSpan Delay = TimeSpan.FromSeconds(1);

    /// <summary>A step inside a pass moves to the next frame and adds the delay.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Advance_InsideAPass_MovesToTheNextFrame()
    {
        var next = GifTiming.Advance(default, Delay, Frames, null, null);

        await Assert.That(next.Current).IsEqualTo(1);
        await Assert.That(next.Elapsed).IsEqualTo(Delay);
        await Assert.That(next.IsComplete).IsFalse();
    }

    /// <summary>The end of a pass counts it and starts again, until the pass limit is reached.</summary>
    /// <param name="passes">The limit, or null for none.</param>
    /// <param name="current">The expected frame.</param>
    /// <param name="isComplete">Whether playback ended.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, 0, false)]
    [Arguments(2D, 0, false)]
    [Arguments(1D, Frames, true)]
    public async Task Advance_AtTheEndOfAPass_CountsIt(double? passes, int current, bool isComplete)
    {
        GifPosition last = new(Frames - 1, 0, TimeSpan.Zero, false);
        var next = GifTiming.Advance(last, Delay, Frames, null, passes);

        await Assert.That(next.Current).IsEqualTo(current);
        await Assert.That(next.Count).IsEqualTo(1);
        await Assert.That(next.IsComplete).IsEqualTo(isComplete);
    }

    /// <summary>The time limit ends playback in the middle of a pass.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Advance_AtTheTimeLimit_Completes()
    {
        var next = GifTiming.Advance(default, Delay, Frames, Delay, null);

        await Assert.That(next.Current).IsEqualTo(1);
        await Assert.That(next.IsComplete).IsTrue();
    }
}
