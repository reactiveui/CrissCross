// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Waits between GIF frames and tracks when playback reaches its repeat limit.</summary>
/// <param name="repeatBehavior">The initial playback limit as a duration, count or continuous repeat.</param>
internal sealed class TimingManager(RepeatBehavior repeatBehavior)
{
    /// <summary>The frame delays in playback order.</summary>
    private readonly List<TimeSpan> _timeSpans = [];

    /// <summary>Where playback has got to.</summary>
    private TimingState _state = new(TimeSpan.Zero, repeatBehavior, null, 0, 0, false);

    /// <summary>Gets or sets the playback limit. Changes take effect when the next frame delay starts.</summary>
    internal RepeatBehavior RepeatBehavior
    {
        get => _state.RepeatBehavior;
        set => _state = _state with { RepeatBehavior = value };
    }

    /// <summary>Gets a value indicating whether playback is complete.</summary>
    internal bool IsComplete => _state.IsComplete;

    /// <summary>Gets a value indicating whether the next advance waits for playback to resume.</summary>
    internal bool IsPaused => _state.Pause is not null;

    /// <summary>Moves playback on by one frame.</summary>
    /// <param name="state">Where playback was.</param>
    /// <param name="delay">How long the frame was shown.</param>
    /// <param name="repeatBehavior">The playback limit in force when the frame was shown.</param>
    /// <param name="frameCount">The number of frames.</param>
    /// <returns>Where playback is now, and whether this step reached the limit.</returns>
    internal static TimingStep Advance(
        in TimingState state,
        TimeSpan delay,
        RepeatBehavior repeatBehavior,
        int frameCount)
    {
        var next = GifTiming.Advance(
            new(state.Current, state.Count, state.Elapsed, state.IsComplete),
            delay,
            frameCount,
            repeatBehavior.HasDuration ? repeatBehavior.Duration : null,
            repeatBehavior.HasCount ? repeatBehavior.Count : null);
        return new(state with { Current = next.Current, Count = next.Count, Elapsed = next.Elapsed, IsComplete = next.IsComplete }, next.IsComplete);
    }

    /// <summary>Appends a frame delay to the playback sequence.</summary>
    /// <param name="timeSpan">How long to hold the frame before advancing.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Add(TimeSpan timeSpan) => _timeSpans.Add(timeSpan);

    /// <summary>Waits for the current frame's delay and advances if the repeat setting allows it.</summary>
    /// <param name="cancellationToken">Cancels the pause wait or frame delay.</param>
    /// <returns>A task that yields true to play the next frame, or false when playback ends.</returns>
    /// <remarks>Add at least one frame delay before advancing for the first time.</remarks>
    internal async Task<bool> NextAsync(CancellationToken cancellationToken)
    {
        if (IsComplete)
        {
            return false;
        }

        await IsPausedAsync(cancellationToken);

        var repeatBehavior = RepeatBehavior;

        var ts = _timeSpans[_state.Current];
        await Task.Delay(ts, cancellationToken);

        // The state is read again after the wait, because playback can be reset or paused during it.
        var (next, completed) = Advance(_state, ts, repeatBehavior, _timeSpans.Count);
        _state = next;
        return !completed;
    }

    /// <summary>Resets playback to the first frame and clears its progress. It does not resume a pause.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Reset() => _state = _state with { Current = 0, Count = 0, Elapsed = TimeSpan.Zero, IsComplete = false };

    /// <summary>Pauses the next advance without interrupting a frame delay in progress.</summary>
    internal void Pause()
    {
        if (IsPaused)
        {
            return; // Make this a no-op.
        }

        _state = _state with { Pause = new(TaskCreationOptions.RunContinuationsAsynchronously) };
    }

    /// <summary>Releases an advance waiting for playback to resume.</summary>
    internal void Resume()
    {
        var pause = _state.Pause;
        if (pause is null)
        {
            return; // Make this a no-op.
        }

        _ = pause.TrySetResult(0);
        _state = _state with { Pause = null };
    }

    /// <summary>Waits for playback to resume if it is paused.</summary>
    /// <param name="cancellationToken">Cancels this wait without resuming playback.</param>
    /// <returns>A task that completes once playback resumes, or immediately if playback is not paused.</returns>
    private Task IsPausedAsync(CancellationToken cancellationToken)
    {
        var pause = _state.Pause;
        return pause is not null ? pause.Task.WithCancellationToken(cancellationToken) : Task.CompletedTask;
    }
}
