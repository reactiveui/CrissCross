// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
using static CrissCross.Reactive.WPF.UI.Tests.AnimatorPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;
using static CrissCross.WPF.UI.Tests.AnimatorPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>Animator</c> reports failures, stops loading and draws rows.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>The rows that reach every pass of an interlaced frame more than once.</summary>
    private const int TallestFrame = 20;

    /// <summary>Verifies every way of drawing a frame reports a color the table does not have.</summary>
    /// <param name="cached">Whether the frames are decoded up front.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Drawing_ReportsAColorOutsideTheTable(bool cached)
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        async Task<bool> HoldsAsync()
        {
            const byte Missing = 3;
            const int Two = 2;
            var builder = new GifBuilder().Header(1, 1, TwoColorTable).ColorTable(Two);
            _ = builder.Frame(GifFrameDisposalMethod.None, 0, [Missing]).Bytes(EndOfFile);
            await using var stream = builder.ToStream();
            using var animator = await ImageAnimator.CreateAsync(stream, new(1), new(), cached, ControlResourceLimits.Default);
            List<AnimationErrorKind> reported = [];
            var next = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            animator.Error += (_, args) =>
            {
                reported.Add(args.Kind);
                _ = next.TrySetResult();
            };

            await animator.ShowFirstFrameAsync();
            animator.Pause();
            animator.Rewind();
            if (!await UiWait.Within(next.Task))
            {
                return false;
            }

            var before = reported.Count;
            next = new(TaskCreationOptions.RunContinuationsAsynchronously);
            animator.Play();
            return await UiWait.Within(next.Task) && reported.Count > before && reported.TrueForAll(static kind => kind == AnimationErrorKind.Rendering);
        }
    }

    /// <summary>Verifies each row lands where the file says, whether its rows are stored in order or interlaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drawing_PutsEachRowWhereItBelongs()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            foreach (var (height, interlaced, cached) in Gen.Select(Gen.Int[1, TallestFrame], Gen.Bool, Gen.Bool, Drawn.Of).Array[30].Single())
            {
                await using var stream = Rows(height, interlaced);
                using var animator = await ImageAnimator.CreateAsync(stream, default, new(), cached, ControlResourceLimits.Default);
                await animator.ShowFirstFrameAsync();
                var pixels = new byte[height * PixelBytes];
                animator.Bitmap.CopyPixels(pixels, PixelBytes, 0);
                var order = StoredOrder(height, interlaced);
                for (var stored = 0; stored < height; stored++)
                {
                    // The table counts up through its red, green and blue bytes, and blue is drawn first.
                    const int Channels = 3;
                    const int BlueChannel = 2;
                    var blue = pixels[order[stored] * PixelBytes];
                    if (blue != (stored % TableColors * Channels) + BlueChannel)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    /// <summary>Lists the screen row of each stored row, as the GIF specification orders them.</summary>
    /// <param name="height">The number of rows.</param>
    /// <param name="interlaced">Whether the rows are interlaced.</param>
    /// <returns>The screen rows.</returns>
    private static List<int> StoredOrder(int height, bool interlaced)
    {
        const int Eighth = 8;
        const int Quarter = 4;
        const int Half = 2;
        List<int> order = [];
        Drawn<int, int>[] passes = interlaced ? [Drawn.Of(0, Eighth), Drawn.Of(Quarter, Eighth), Drawn.Of(Half, Quarter), Drawn.Of(1, Half)] : [Drawn.Of(0, 1)];
        foreach (var (start, step) in passes)
        {
            for (var row = start; row < height; row += step)
            {
                order.Add(row);
            }
        }

        return order;
    }
}
