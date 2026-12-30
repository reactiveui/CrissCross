// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how many frames <c>TimingManager</c> lets an animation show.</summary>
public sealed class TimingManagerPropertyTests
{
    /// <summary>The number of generated cases, each of which waits on real timers.</summary>
    private const int Cases = 25;

    /// <summary>Verifies a repeat count shows every frame for each started repeat, then completes once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NextAsync_RepeatsForTheCount() =>
        Gen.Select(Gen.Int[1, 4], Gen.Int[0, 6], Drawn.Of).SampleAsync(
            static (frames, halves) =>
            {
                const double Half = 0.5;
                var count = halves * Half;
                var timing = Frames(new(count), frames, TimeSpan.Zero);
                var passes = Math.Max(1, (int)Math.Ceiling(count));
                return CompletesAfter(timing, (passes * frames) - 1);
            },
            iter: Cases,
            threads: 1);

    /// <summary>Verifies a repeat duration stops once the frame delays add up to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NextAsync_StopsAtTheDuration() =>
        Gen.Select(Gen.Int[1, 4], Gen.Int[0, 6], Drawn.Of).SampleAsync(
            static async (frames, milliseconds) =>
            {
                var timing = Frames(new(TimeSpan.FromMilliseconds(milliseconds)), frames, TimeSpan.FromMilliseconds(1));
                return await CompletesAfter(timing, Math.Max(1, milliseconds) - 1);
            },
            iter: Cases,
            threads: 1);

    /// <summary>Verifies an endless repeat never completes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NextAsync_Forever_NeverCompletes()
    {
        const int Passes = 3;
        const int FrameCount = 2;
        var timing = Frames(RepeatBehavior.Forever, FrameCount, TimeSpan.Zero);
        for (var call = 0; call < Passes * FrameCount; call++)
        {
            await Assert.That(await timing.NextAsync(CancellationToken.None)).IsTrue();
        }

        await Assert.That(timing.IsComplete).IsFalse();
    }

    /// <summary>Verifies a paused animation holds its next frame until resumed, and a second call changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NextAsync_WhenPaused_WaitsForResume()
    {
        var timing = Frames(RepeatBehavior.Forever, 1, TimeSpan.Zero);
        timing.Resume();
        timing.Pause();
        timing.Pause();
        var next = timing.NextAsync(CancellationToken.None);
        var held = !next.IsCompleted && timing.IsPaused;
        timing.Resume();

        await Assert.That(held).IsTrue();
        await Assert.That(await UiWait.Within(next)).IsTrue();
        await Assert.That(await next).IsTrue();
        await Assert.That(timing.IsPaused).IsFalse();
    }

    /// <summary>Verifies cancelling ends the wait of a paused animation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NextAsync_WhenPaused_CanBeCancelled()
    {
        var timing = Frames(RepeatBehavior.Forever, 1, TimeSpan.Zero);
        timing.Pause();
        using var cancellation = new CancellationTokenSource();
        var next = timing.NextAsync(cancellation.Token);
        await cancellation.CancelAsync();

        await Assert.That(async () => await next).Throws<OperationCanceledException>();
    }

    /// <summary>Verifies each step moves on one frame and completes at the count, leaving the other values alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Advance_WithACount_FollowsTheModel()
    {
        Gen.Select(Gen.Int[1, 5], Gen.Int[1, 4], Gen.Int[0, 1000].Array[1, 30], Drawn.Of).Sample(static (frames, passes, delays) =>
        {
            var repeat = new RepeatBehavior(passes);
            var pause = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var state = new TimingState(TimeSpan.Zero, repeat, pause, 0, 0, false);
            var elapsed = TimeSpan.Zero;
            for (var step = 1; step <= Math.Min(delays.Length, passes * frames); step++)
            {
                var delay = TimeSpan.FromMilliseconds(delays[step - 1]);
                elapsed += delay;
                var (next, completed) = TimingManager.Advance(state, delay, repeat, frames);
                var last = step == passes * frames;
                if (completed != last
                    || next != new TimingState(elapsed, repeat, pause, last ? frames : step % frames, step / frames, last))
                {
                    return false;
                }

                state = next;
            }

            return true;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a duration completes at the first step that reaches it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Advance_WithADuration_CompletesOnceReached()
    {
        Gen.Select(Gen.Int[1, 5], Gen.Int[0, 100], Gen.Int[1, 20].Array[1, 30], Drawn.Of).Sample(static (frames, limit, delays) =>
        {
            var repeat = new RepeatBehavior(TimeSpan.FromMilliseconds(limit));
            var state = new TimingState(TimeSpan.Zero, repeat, null, 0, 0, false);
            var total = 0;
            foreach (var milliseconds in delays)
            {
                total += milliseconds;
                var (next, completed) = TimingManager.Advance(state, TimeSpan.FromMilliseconds(milliseconds), repeat, frames);
                if (completed != (total >= limit) || next.IsComplete != completed)
                {
                    return false;
                }

                if (completed)
                {
                    break;
                }

                state = next;
            }

            return true;
        });

        await Task.CompletedTask;
    }

    /// <summary>A timing manager nobody listens to plays to its end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NextAsync_EndsWithoutAListener()
    {
        const int MostSteps = 4;
        var manager = new TimingManager(new RepeatBehavior(1));
        manager.Add(TimeSpan.FromMilliseconds(1));
        var steps = 0;
        while (steps < MostSteps && await manager.NextAsync(CancellationToken.None))
        {
            steps++;
        }

        await Assert.That(steps).IsLessThan(MostSteps);
    }

    /// <summary>Builds a manager holding equal frames.</summary>
    /// <param name="repeat">The repeat rule.</param>
    /// <param name="frames">The number of frames.</param>
    /// <param name="delay">The delay of each frame.</param>
    /// <returns>The manager.</returns>
    private static TimingManager Frames(RepeatBehavior repeat, int frames, TimeSpan delay)
    {
        var timing = new TimingManager(repeat);
        for (var i = 0; i < frames; i++)
        {
            timing.Add(delay);
        }

        return timing;
    }

    /// <summary>Plays a manager to its end, twice, resetting in between.</summary>
    /// <param name="timing">The manager.</param>
    /// <param name="frames">The number of further frames expected.</param>
    /// <returns>Whether it showed that many frames and completed once each time.</returns>
    private static async Task<bool> CompletesAfter(TimingManager timing, int frames)
    {
        const int Runs = 2;
        for (var run = 1; run <= Runs; run++)
        {
            var shown = 0;
            while (shown <= frames && await timing.NextAsync(CancellationToken.None))
            {
                shown++;
            }

            if (shown != frames || !timing.IsComplete || await timing.NextAsync(CancellationToken.None))
            {
                return false;
            }

            timing.Reset();
        }

        return !timing.IsComplete;
    }
}
