// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
#else
using CrissCross.WinUI.UI.Controls;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compares the recorded playback position with a plain model of GIF playback.</summary>
public sealed class TimingStatePropertyTests
{
    /// <summary>Playback ends when the requested passes or the requested duration have been shown.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test.</returns>
    [Test]
    public async Task AdvanceFollowsAPlainPlaybackModel()
    {
        var generator = Gen.Select(
            Gen.Int[1, 5],
            Gen.Int[1, 4],
            Gen.Bool,
            Gen.Int[1, 400],
            Gen.Int[1, 50].Array[1, 40],
            Drawn.Of);

        generator.Sample(static (frames, passes, byDuration, limit, delays) =>
        {
            var repeat = byDuration
                ? new GifRepeat(null, TimeSpan.FromMilliseconds(limit))
                : new GifRepeat(passes, null);
            var state = new TimingState(TimeSpan.Zero, repeat, 1, null, 0, 0, false);
            var shown = 0;
            var elapsed = 0;
            foreach (var delay in delays)
            {
                if (state.IsComplete)
                {
                    break;
                }

                state = TimingManager.Advance(state, TimeSpan.FromMilliseconds(delay), frames);
                shown++;
                elapsed += delay;

                var done = byDuration ? elapsed >= limit : shown >= frames * passes;
                if (state.IsComplete != done
                    || state.Elapsed != TimeSpan.FromMilliseconds(elapsed)
                    || (!done && (state.Current != shown % frames || state.Count != shown / frames))
                    || state.Repeat != repeat
                    || state.DelayScale is not 1D
                    || state.Pause is not null)
                {
                    return false;
                }
            }

            return true;
        });

        await Task.CompletedTask;
    }
}
