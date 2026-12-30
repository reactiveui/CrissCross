// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The timing rules of GIF playback.</summary>
internal static class GifTiming
{
    /// <summary>The delay of a frame that does not declare one, in milliseconds.</summary>
    private const int DefaultFrameDelayMilliseconds = 100;

    /// <summary>Gets how long a frame is shown at the GIF's own speed.</summary>
    /// <param name="frame">The frame.</param>
    /// <returns>The frame's delay, or 100 milliseconds when it declares none or zero.</returns>
    internal static TimeSpan FrameDelay(GifFrame frame)
    {
        var delay = frame.GraphicControl?.Delay ?? 0;
        return TimeSpan.FromMilliseconds(delay == 0 ? DefaultFrameDelayMilliseconds : delay);
    }

    /// <summary>Works out where playback is after one frame delay.</summary>
    /// <param name="position">The position before the delay.</param>
    /// <param name="delay">How long the frame was shown.</param>
    /// <param name="frameCount">The number of frames in one pass.</param>
    /// <param name="duration">The playback time limit, or null for none.</param>
    /// <param name="passes">The limit on passes, or null for none.</param>
    /// <returns>
    /// The next position. A position that reached a limit is complete and keeps the index after the frame it showed, which is
    /// the number of frames at the end of a pass.
    /// </returns>
    internal static GifPosition Advance(in GifPosition position, TimeSpan delay, int frameCount, TimeSpan? duration, double? passes)
    {
        var next = position with { Current = position.Current + 1, Elapsed = position.Elapsed + delay };
        if (next.Elapsed >= duration)
        {
            return next with { IsComplete = true };
        }

        if (next.Current < frameCount)
        {
            return next;
        }

        var finished = next.Count + 1;
        return finished >= passes
            ? next with { Count = finished, IsComplete = true }
            : next with { Current = 0, Count = finished };
    }
}
