// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>Animator</c> disposes of each frame before drawing the next.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>The bytes of each drawn pixel: blue, green, red and alpha.</summary>
    private const int PixelBytes = 4;

    /// <summary>The first color of the generated color table, as drawn.</summary>
    private const uint First = 0xFF000102;

    /// <summary>The second color of the generated color table, as drawn.</summary>
    private const uint Second = 0xFF030405;

    /// <summary>The third color of the generated color table, as drawn.</summary>
    private const uint Third = 0xFF060708;

    /// <summary>
    /// Verifies the disposal method of a frame decides what stays on the canvas. The first frame fills two pixels, the
    /// second covers the left one and the third covers the right one.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Play_DisposesOfEachFrameAsItAsks()
    {
        foreach (var disposal in Enum.GetValues<GifFrameDisposalMethod>())
        {
            var expected = disposal switch
            {
                GifFrameDisposalMethod.RestoreBackground => 0U,
                GifFrameDisposalMethod.RestorePrevious => First,
                _ => Second,
            };

            var (left, right) = await PlayThreeFrames(disposal);
            await Assert.That(left).IsEqualTo(expected);
            await Assert.That(right).IsEqualTo(Third);
        }
    }

    /// <summary>Verifies the bitmap can be read while a frame is still being read from the image.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bitmap_CanBeReadWhileAFrameIsPending()
    {
        await using var source = TestAnimation.Create(1, 1);
        await using var stream = new HeldStream(source.ToArray());
        var metadata = await GifDataStream.ReadAsync(stream);
        var animator = ExposedAnimator.Create(stream, metadata);
        stream.Hold(true);
        var showing = animator.ShowFirstFrameAsync();
        var pixels = new byte[animator.Bitmap.PixelWidth * animator.Bitmap.PixelHeight * PixelBytes];
        animator.Bitmap.CopyPixels(pixels, animator.Bitmap.PixelWidth * PixelBytes, 0);
        var pending = !showing.IsCompleted;
        animator.Dispose();
        await stream.DisposeAsync();
        await showing.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing | ConfigureAwaitOptions.ContinueOnCapturedContext);
        await Assert.That(pending).IsTrue();
    }

    /// <summary>Verifies the state the animator reports follows any run of play and pause calls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlayAndPause_AreReported()
    {
        const int Frames = 4;
        const int Calls = 8;
        const ushort Delay = 20;
        await using var stream = TestAnimation.Create(Frames, Delay);
        var metadata = await GifDataStream.ReadAsync(stream);
        using var animator = ExposedAnimator.Create(stream, metadata);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        animator.AnimationStarted += (_, _) => started.TrySetResult();
        var named = !string.IsNullOrEmpty(animator.ToString());
        var follows = true;
        Gen.Bool.Array[1, Calls].Sample(
            calls =>
            {
                foreach (var play in calls)
                {
                    if (play)
                    {
                        animator.Play();
                    }
                    else
                    {
                        animator.Pause();
                    }

                    follows &= animator.IsPaused != play && !animator.IsComplete;
                }
            },
            iter: 10,
            threads: 1);
        animator.Play();
        await Assert.That(await UiWait.Within(started.Task) && named && follows).IsTrue();
    }

    /// <summary>Verifies a load broken by a cancellation ends canceled, and any other load ends as it did.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LoadUnlessCanceledAsync_ReportsAFailureAfterCancellationAsCanceled()
    {
        await Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).SampleAsync(static async (canceled, fails) =>
        {
            using var source = new CancellationTokenSource();
            if (canceled)
            {
                await source.CancelAsync();
            }

            var load = Animator.LoadUnlessCanceledAsync(
                _ => fails ? Task.FromException(new IOException("broken")) : Task.CompletedTask,
                source.Token);
            await load.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            return load.IsCanceled == (canceled && fails) && load.IsFaulted == (!canceled && fails);
        });
        await Task.CompletedTask;
    }

    /// <summary>Plays an image whose second frame uses a disposal method and reads the finished canvas.</summary>
    /// <param name="disposal">The disposal method of the second frame.</param>
    /// <returns>The colors of the left and right pixels.</returns>
    /// <exception cref="TimeoutException">The animation did not finish in time.</exception>
    private static async Task<Drawn<uint, uint>> PlayThreeFrames(GifFrameDisposalMethod disposal)
    {
        const byte GlobalTableOfFour = 0x81;
        const int Colors = 4;
        const byte Trailer = 0x3B;
        const byte ThirdIndex = 2;
        const int Width = 2;
        var builder = new GifBuilder().Header(Width, 1, GlobalTableOfFour).ColorTable(Colors);
        _ = builder.Frame(GifFrameDisposalMethod.DoNotDispose, 0, [0, 0])
            .Frame(disposal, 0, [1])
            .Frame(GifFrameDisposalMethod.None, 1, [ThirdIndex]);
        await using var stream = builder.Bytes(Trailer).ToStream();
        var metadata = await GifDataStream.ReadAsync(stream);
        using var animator = ExposedAnimator.Create(stream, metadata);
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        animator.AnimationCompleted += (_, _) => finished.TrySetResult();
        animator.Play();
        if (!await UiWait.Within(finished.Task))
        {
            throw new TimeoutException("The animation did not finish.");
        }

        var pixels = new byte[PixelBytes + PixelBytes];
        animator.Bitmap.CopyPixels(pixels, pixels.Length, 0);
        return Drawn.Of(BitConverter.ToUInt32(pixels, 0), BitConverter.ToUInt32(pixels, PixelBytes));
    }
}
