// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media.Animation;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media.Animation;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>Animator</c> reports failures, stops loading and draws rows.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>The colors of the table the rows are drawn with.</summary>
    internal const int TableColors = 4;

    /// <summary>The packed screen field for a global table of two colors.</summary>
    internal const byte TwoColorTable = 0x80;

    /// <summary>The image separator.</summary>
    internal const byte ImageSeparator = 0x2C;

    /// <summary>The end of the file.</summary>
    internal const byte EndOfFile = 0x3B;

    /// <summary>The smallest code size of the compressed pixels.</summary>
    private const byte RowCodeSize = 2;

    /// <summary>The packed screen field for a global table of four colors.</summary>
    private const byte FourColorTable = 0x81;

    /// <summary>Verifies disposing while the frames are still being decoded ends quietly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileFramesLoadReportsNothing()
    {
        await using var source = Rows(1, false);
        await using var gated = new GatedStream(source.ToArray());
        var metadata = await GifDataStream.ReadAsync(gated);
        gated.Hold();
        var animator = ExposedAnimator.Create(gated, null, metadata);
        var errors = 0;
        animator.Error += (_, _) => errors++;
        var shown = animator.ShowFirstFrameAsync();
        animator.Play();
        animator.Dispose();
        gated.Release();
        await Assert.That(await UiWait.Within(shown)).IsTrue();
        await Assert.That(errors).IsEqualTo(0);
    }

    /// <summary>Verifies a stream the animator owns that fails to close does not fail the disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_SurvivesAStreamThatFailsToClose()
    {
        await using var source = Rows(1, false);
        await using var gated = new GatedStream(source.ToArray());
        var metadata = await GifDataStream.ReadAsync(gated);
        var animator = ExposedAnimator.Create(gated, new("https://example.com/a.gif"), metadata);
        await animator.ShowFirstFrameAsync();
        gated.FailNextClose();
        animator.Dispose();
        await Assert.That(gated.CloseFailed).IsTrue();
    }

    /// <summary>Verifies a stream that cannot seek is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateAsyncCore_RefusesAStreamThatCannotSeek()
    {
        await using var stream = new GatedStream([]) { Seekable = false };

        await Assert.That(() => Animator.CreateAsyncCore(stream, metadata => ExposedAnimator.Create(stream, metadata)))
            .Throws<ArgumentException>();
    }

    /// <summary>Verifies an animator nobody listens to reports its events without failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Events_WithoutAListener_AreAccepted()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            await using var stream = Rows(1 + 1, false);
            using var animator = await Animator.CreateAsyncCore(stream, metadata => ExposedAnimator.Create(stream, metadata));
            animator.ExposedNotify(new InvalidOperationException());
            return true;
        }
    }

    /// <summary>Builds one frame a column wide, with each stored row in the next color of the table.</summary>
    /// <param name="height">The number of rows.</param>
    /// <param name="interlaced">Whether the rows are marked as interlaced.</param>
    /// <returns>The image.</returns>
    internal static MemoryStream Rows(int height, bool interlaced)
    {
        const byte InterlaceFlag = 0x40;
        var pixels = new byte[height];
        for (var i = 0; i < height; i++)
        {
            pixels[i] = (byte)(i % TableColors);
        }

        var builder = new GifBuilder().Header(1, (ushort)height, FourColorTable).ColorTable(TableColors);
        return builder.Bytes(ImageSeparator).Number(0).Number(0).Number(1).Number((ushort)height)
            .Bytes(interlaced ? InterlaceFlag : (byte)0, RowCodeSize)
            .DataBlocks(GifCompressor.Compress(pixels, RowCodeSize))
            .Bytes(EndOfFile)
            .ToStream();
    }
}
