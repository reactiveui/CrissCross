// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
using CrissCross.WinUI.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Waits between GIF frames and tracks when playback reaches its repeat limit.</summary>
/// <param name="delays">The delay of each frame in playback order. There is at least one.</param>
/// <param name="repeat">The playback limit at the start.</param>
internal sealed class TimingManager(TimeSpan[] delays, GifRepeat repeat)
{
    /// <summary>The shortest delay between two frames, which leaves time for other work.</summary>
    private static readonly TimeSpan MinimumDelay = TimeSpan.FromMilliseconds(1);

    /// <summary>Where playback has got to.</summary>
    private TimingState _state = new(TimeSpan.Zero, repeat, 1, null, 0, 0, false);

    /// <summary>Gets or sets the playback limit. A change takes effect when a frame delay ends.</summary>
    internal GifRepeat Repeat
    {
        get => _state.Repeat;
        set => _state = _state with { Repeat = value };
    }

    /// <summary>Gets or sets the factor that stretches every frame delay. One plays at the GIF's own speed.</summary>
    internal double DelayScale
    {
        get => _state.DelayScale;
        set => _state = _state with { DelayScale = value };
    }

    /// <summary>Gets a value indicating whether playback is complete.</summary>
    internal bool IsComplete => _state.IsComplete;

    /// <summary>Gets a value indicating whether the next advance waits for playback to resume.</summary>
    internal bool IsPaused => _state.Pause is not null;

    /// <summary>Gets the duration of one pass through the frames at the GIF's own speed.</summary>
    internal TimeSpan PassDuration { get; } = Sum(delays);

    /// <summary>Works out where playback is after one frame delay.</summary>
    /// <param name="state">The position before the delay.</param>
    /// <param name="delay">How long the current frame was shown.</param>
    /// <param name="frameCount">The number of frames in one pass.</param>
    /// <returns>The next position. It is complete when no further frame plays.</returns>
    internal static TimingState Advance(in TimingState state, TimeSpan delay, int frameCount)
    {
        var next = GifTiming.Advance(
            new(state.Current, state.Count, state.Elapsed, state.IsComplete),
            delay,
            frameCount,
            state.Repeat.Duration,
            state.Repeat.Count);

        // The current frame always has a delay, so the end of a pass is the first frame again.
        var current = next.Current < frameCount ? next.Current : 0;
        return state with { Current = current, Count = next.Count, Elapsed = next.Elapsed, IsComplete = next.IsComplete };
    }

    /// <summary>Reads the delay of every frame.</summary>
    /// <param name="frames">The frames in playback order.</param>
    /// <returns>The delays. A frame without a delay gets 100 milliseconds.</returns>
    internal static TimeSpan[] GetDelays(IList<GifFrame> frames)
    {
        var delays = new TimeSpan[frames.Count];
        for (var index = 0; index < delays.Length; index++)
        {
            delays[index] = GifTiming.FrameDelay(frames[index]);
        }

        return delays;
    }

    /// <summary>Works out the factor that turns the GIF's own speed into the requested speed.</summary>
    /// <param name="passDuration">The duration of one pass at the GIF's own speed.</param>
    /// <param name="requestedDuration">The requested duration of one pass, or null to keep the GIF's own.</param>
    /// <param name="speedRatio">The speed multiplier, or null for normal speed.</param>
    /// <returns>The factor for every frame delay. Requests that are not above zero are ignored.</returns>
    internal static double GetDelayScale(TimeSpan passDuration, TimeSpan? requestedDuration, double? speedRatio)
    {
        var scale = requestedDuration is { } requested && requested > TimeSpan.Zero && passDuration > TimeSpan.Zero
            ? requested / passDuration
            : 1;
        return speedRatio is > 0 and < double.PositiveInfinity ? scale / speedRatio.Value : scale;
    }

    /// <summary>Waits for the current frame's delay and advances if the repeat setting allows it.</summary>
    /// <param name="cancellationToken">Cancels the pause wait or frame delay.</param>
    /// <returns>A task that yields true to play the next frame, or false when playback ends.</returns>
    internal async Task<bool> NextAsync(CancellationToken cancellationToken)
    {
        if (IsComplete)
        {
            return false;
        }

        if (_state.Pause is { } pause)
        {
            await pause.Task.WaitAsync(cancellationToken);
        }

        var delay = GetCurrentDelay();
        await Task.Delay(delay, cancellationToken);

        // A canceled run must not move the position of the run that replaces it.
        cancellationToken.ThrowIfCancellationRequested();
        return Advance(delay);
    }

    /// <summary>Gets how long to hold the current frame.</summary>
    /// <returns>The frame's delay at the requested speed.</returns>
    internal TimeSpan GetCurrentDelay()
    {
        var delay = delays[_state.Current] * DelayScale;
        return delay < MinimumDelay ? MinimumDelay : delay;
    }

    /// <summary>Moves on to the next frame unless playback has reached its limit.</summary>
    /// <param name="delay">How long the current frame was shown.</param>
    /// <returns>True to play the next frame, or false when playback ends.</returns>
    internal bool Advance(TimeSpan delay)
    {
        _state = Advance(_state, delay, delays.Length);
        return !_state.IsComplete;
    }

    /// <summary>Resets playback to the first frame and clears its progress. It does not resume a pause.</summary>
    internal void Reset() => _state = _state with { Current = 0, Count = 0, Elapsed = TimeSpan.Zero, IsComplete = false };

    /// <summary>Pauses the next advance without interrupting a frame delay in progress.</summary>
    internal void Pause()
    {
        if (IsPaused)
        {
            return;
        }

        _state = _state with { Pause = new(TaskCreationOptions.RunContinuationsAsynchronously) };
    }

    /// <summary>Releases an advance waiting for playback to resume.</summary>
    internal void Resume()
    {
        var pause = _state.Pause;
        _state = _state with { Pause = null };
        _ = pause?.TrySetResult();
    }

    /// <summary>Adds up the frame delays.</summary>
    /// <param name="delays">The delays.</param>
    /// <returns>The duration of one pass.</returns>
    private static TimeSpan Sum(TimeSpan[] delays)
    {
        var total = TimeSpan.Zero;
        foreach (var delay in delays)
        {
            total += delay;
        }

        return total;
    }
}
