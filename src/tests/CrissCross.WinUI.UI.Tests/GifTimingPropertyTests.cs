// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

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

/// <summary>Checks the rules of <c>GifTiming</c> over generated animations.</summary>
public sealed class GifTimingPropertyTests
{
    /// <summary>The most generated frames.</summary>
    private const int MostFrames = 20;

    /// <summary>The most generated passes.</summary>
    private const int MostPasses = 5;

    /// <summary>A pass limit plays every frame once per pass and then ends.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Advance_PlaysEveryFrameOfEveryPass()
    {
        Gen.Select(Gen.Int[1, MostFrames], Gen.Int[1, MostPasses], Drawn.Of).Sample(static (frames, passes) =>
        {
            var position = default(GifPosition);
            var steps = 0;
            while (!position.IsComplete && steps <= frames * passes)
            {
                position = GifTiming.Advance(position, TimeSpan.FromMilliseconds(1), frames, null, passes);
                steps++;
            }

            return steps == frames * passes
                && position.Count == passes
                && position.Elapsed == TimeSpan.FromMilliseconds(steps);
        });
        await Task.CompletedTask;
    }
}
