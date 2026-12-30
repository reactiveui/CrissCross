// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Where playback has got to.</summary>
/// <param name="Elapsed">The sum of the completed frame delays. It excludes time spent paused.</param>
/// <param name="Repeat">The playback limit.</param>
/// <param name="DelayScale">The factor applied to every frame delay.</param>
/// <param name="Pause">The signal that releases the pause wait, or null while playing.</param>
/// <param name="Current">The zero-based index of the frame whose delay is next.</param>
/// <param name="Count">The number of completed passes through the frame list.</param>
/// <param name="IsComplete">Whether playback reached its limit.</param>
internal readonly record struct TimingState(
    TimeSpan Elapsed,
    GifRepeat Repeat,
    double DelayScale,
    TaskCompletionSource? Pause,
    int Current,
    int Count,
    bool IsComplete);
