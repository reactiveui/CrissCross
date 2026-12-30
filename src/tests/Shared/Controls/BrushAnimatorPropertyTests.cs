// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using System.Windows.Media.Animation;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using System.Windows.Media.Animation;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BrushAnimator</c> and the members it takes from <c>Animator</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class BrushAnimatorPropertyTests
#else
public sealed partial class BrushAnimatorPropertyTests
#endif
{
    /// <summary>The longest generated animation.</summary>
    private const int MostFrames = 4;

    /// <summary>The longest wait for an animation to finish, in seconds.</summary>
    private const int Patience = 10;

    /// <summary>Verifies an animation plays each frame once, then reports completion and can play again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Play_RunsToCompletionAndAgain()
    {
        for (var frames = 1; frames <= MostFrames; frames++)
        {
            await Assert.That(await PlaysTwice(frames)).IsTrue();
        }
    }

    /// <summary>Verifies the state of a new animator, and pausing and rewinding it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pause_HoldsTheAnimation()
    {
        await using var stream = TestAnimation.Create(MostFrames, 1);
        using var animator = await BrushAnimator.CreateAsync(stream, new(1));
        var fresh = animator.FrameCount == MostFrames && animator.CurrentFrameIndex == 0
            && !animator.IsComplete && !animator.IsPaused
            && animator.Brush is ImageBrush { ImageSource: not null }
            && animator.RepeatBehavior == new RepeatBehavior(1)
            && animator.ToString().StartsWith("GIF: ", StringComparison.Ordinal);
        animator.Pause();
        animator.Pause();
        var paused = animator.IsPaused;
        animator.Rewind();
        animator.Play();
        var resumed = !animator.IsPaused;
        animator.Pause();
        animator.Play();
        animator.RepeatBehavior = RepeatBehavior.Forever;
        animator.RepeatBehavior = RepeatBehavior.Forever;
        await Assert.That(fresh).IsTrue();
        await Assert.That(paused).IsTrue();
        await Assert.That(resumed).IsTrue();
        await Assert.That(animator.IsPaused).IsFalse();
        await Assert.That(animator.RepeatBehavior).IsEqualTo(RepeatBehavior.Forever);
    }

    /// <summary>Verifies every stream and address factory, with and without cached frames and progress.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateAsync_ReadsStreamsAndAddresses()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                await using (var image = TestAnimation.Create(MostFrames, 1))
                {
                    await File.WriteAllBytesAsync(path, image.ToArray());
                }

                var uri = new Uri(path);
                var once = new RepeatBehavior(1);
                var progress = new Progress<int>();
                await using var stream = TestAnimation.Create(MostFrames, 1);
                using var cached = await BrushAnimator.CreateAsync(stream, once, true);
                BrushAnimator[] fromAddress =
                [
                    await BrushAnimator.CreateAsync(uri, once),
                    await BrushAnimator.CreateAsync(uri, once, progress),
                    await BrushAnimator.CreateAsync(uri, once, true),
                    await BrushAnimator.CreateAsync(uri, once, false, progress),
                ];
                var read = cached.FrameCount == MostFrames;
                foreach (var animator in fromAddress)
                {
                    read &= animator.FrameCount == MostFrames && animator.ToString() == $"GIF: {uri}";
                    animator.Dispose();
                }

                return read;
            }
            finally
            {
                await DeleteWhenClosed(path);
            }
        }
    }

    /// <summary>Verifies the protected notifications reach the subscribers, and disposal can be repeated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Notifications_ReachSubscribers()
    {
        await using var stream = TestAnimation.Create(1, 1);
        var metadata = await GifDataStream.ReadAsync(stream);
        var animator = ExposedAnimator.Create(stream, metadata);
        var failure = new InvalidOperationException();
        List<object?> sources = [];
        var frames = 0;
        Exception? reported = null;
        animator.AnimationStarted += (_, args) => sources.Add(args.Source);
        animator.AnimationCompleted += (_, args) => sources.Add(args.Source);
        animator.CurrentFrameChanged += (_, _) => frames++;
        animator.Error += (_, args) => reported = args.Kind == AnimationErrorKind.Rendering ? args.Exception : null;
        animator.ExposedNotify(failure);
        const int Raised = 2;
        var named = sources.Count == Raised && sources.TrueForAll(source => ReferenceEquals(source, animator));
        animator.Dispose();
        animator.Dispose();
        await Assert.That(named && frames == 1 && ReferenceEquals(reported, failure)).IsTrue();
    }

    /// <summary>Verifies a missing stream is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateAsync_WithoutAStream_Throws() =>
        await Assert.That(static () => BrushAnimator.CreateAsync((Stream)null!, RepeatBehavior.Forever))
            .Throws<ArgumentNullException>();

    /// <summary>Deletes a file once the animators, which close their streams without being waited for, let it go.</summary>
    /// <param name="path">The file.</param>
    /// <returns>A task that finishes when the file is gone.</returns>
    private static async Task DeleteWhenClosed(string path)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(Patience));
        var isDeleted = false;
        while (!isDeleted)
        {
            try
            {
                File.Delete(path);
                isDeleted = true;
            }
            catch (IOException) when (!limit.IsCancellationRequested)
            {
                await Task.Delay(Patience);
            }
        }
    }

    /// <summary>Plays an animation to its end twice.</summary>
    /// <param name="frames">The number of frames.</param>
    /// <returns>True when both runs started, showed the frames and completed.</returns>
    private static async Task<bool> PlaysTwice(int frames)
    {
        await using var stream = TestAnimation.Create(frames, 1);
        using var animator = await BrushAnimator.CreateAsync(stream, new(1));
        List<object> starts = [];
        var changed = 0;
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        animator.AnimationStarted += (_, args) => starts.Add(args.Source);
        animator.CurrentFrameChanged += (_, _) => changed++;
        animator.AnimationCompleted += (_, _) => completion.TrySetResult(true);
        animator.Play();
        _ = await completion.Task.WaitAsync(TimeSpan.FromSeconds(Patience));
        var finished = animator.IsComplete && animator.CurrentFrameIndex == frames - 1;
        completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        animator.Play();
        _ = await completion.Task.WaitAsync(TimeSpan.FromSeconds(Patience));
        const int Runs = 2;

        // A single frame stays on screen, so the current frame never changes.
        return finished && changed >= (frames == 1 ? 0 : frames) && starts.Count == Runs
            && starts.TrueForAll(source => ReferenceEquals(source, animator.Brush));
    }
}
