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

/// <summary>Checks frames that bring their own colors or leave pixels clear.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>A GIF with a see-through color and a loop count plays as the file says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowFirstFrame_LeavesASeeThroughPixelClear()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const ushort Forever = 0;
            const ushort Twice = 2;
            foreach (var loops in (ushort[])[Forever, Twice])
            {
                await using var stream = SeeThrough(loops);
                using var animator = await ImageAnimator.CreateAsync(stream, default, new(), false, ControlResourceLimits.Default);
                await animator.ShowFirstFrameAsync();
                var pixels = new byte[sizeof(int)];
                animator.Bitmap.CopyPixels(pixels, pixels.Length, 0);
                if (pixels[^1] != 0)
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Builds one see-through pixel that repeats the given number of times.</summary>
    /// <param name="loops">The loop count.</param>
    /// <returns>The image.</returns>
    private static MemoryStream SeeThrough(ushort loops)
    {
        const byte Introducer = 0x21;
        const byte ApplicationLabel = 0xFF;
        const byte ControlLabel = 0xF9;
        const byte NameSize = 0x0B;
        const byte LoopSize = 0x03;
        const byte ControlSize = 0x04;
        const byte Transparent = 0x01;
        const byte CodeSize = 2;

        return new GifBuilder().Header(1, 1, TwoColorTable).ColorTable(1 + 1)
            .Bytes(Introducer, ApplicationLabel, NameSize).Text("NETSCAPE2.0").Bytes(LoopSize, 1).Number(loops).Bytes(0)
            .Bytes(Introducer, ControlLabel, ControlSize, Transparent).Number(0).Bytes(0, 0)
            .Bytes(ImageSeparator).Number(0).Number(0).Number(1).Number(1).Bytes(0, CodeSize)
            .DataBlocks(GifCompressor.Compress([0], CodeSize))
            .Bytes(EndOfFile)
            .ToStream();
    }
}
