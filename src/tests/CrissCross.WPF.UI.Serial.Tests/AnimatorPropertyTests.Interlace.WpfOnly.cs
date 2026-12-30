// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using static CrissCross.Reactive.WPF.UI.Tests.AnimatorPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using static CrissCross.WPF.UI.Tests.AnimatorPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks interlaced frames that do not fit the canvas.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>The height of the canvas.</summary>
    private const int CanvasRows = 3;

    /// <summary>An interlaced frame taller than the canvas draws each row that fits where the whole frame puts it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowFirstFrame_OrdersTheRowsOfATallInterlacedFrame()
    {
        var blues = string.Empty;
        _ = await HoldsAsync();

        // The blue byte of color n of the counting color table is 3n + 2, and display row n uses color n.
        await Assert.That(blues).IsEqualTo("2,5,8");

        async Task<bool> HoldsAsync()
        {
            await using var stream = TallInterlaced();
            using var animator = await ImageAnimator.CreateAsync(stream, default, new(), false, ControlResourceLimits.Default);
            await animator.ShowFirstFrameAsync();
            var pixels = new byte[CanvasRows * sizeof(int)];
            animator.Bitmap.CopyPixels(pixels, sizeof(int), 0);
            blues = $"{pixels[0]},{pixels[sizeof(int)]},{pixels[sizeof(int) + sizeof(int)]}";
            return true;
        }
    }

    /// <summary>Builds a frame of five rows, one pixel wide, on a canvas of three rows.</summary>
    /// <returns>The image.</returns>
    private static MemoryStream TallInterlaced()
    {
        const byte FourColorTable = 0x81;
        const byte InterlaceFlag = 0x40;
        const byte CodeSize = 2;

        // The rows are stored in the order 0, 4, 2, 1 and 3.
        byte[] stored = [0, 3, 2, 1, 3];

        return new GifBuilder().Header(1, CanvasRows, FourColorTable).ColorTable(1 << CodeSize)
            .Bytes(ImageSeparator).Number(0).Number(0).Number(1).Number((ushort)stored.Length).Bytes(InterlaceFlag, CodeSize)
            .DataBlocks(GifCompressor.Compress(stored, CodeSize))
            .Bytes(EndOfFile)
            .ToStream();
    }
}
