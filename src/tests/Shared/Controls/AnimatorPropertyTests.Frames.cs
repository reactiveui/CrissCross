// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media.Animation;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media.Animation;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks frames that bring their own colors or leave pixels clear.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>A frame with its own colors and a clear color is shown, and the image says how often it repeats.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Frame_WithItsOwnColorsAndAClearColor_IsShown()
    {
        const int Repeats = 3;
        await using var stream = OwnColors(Repeats);
        using var animator = await ImageAnimator.CreateAsync(stream, default, new(), false, ControlResourceLimits.Default);
        await Assert.That(animator.FrameCount == 1).IsTrue();
    }

    /// <summary>Builds a one pixel image whose frame has a local color table and a transparent index.</summary>
    /// <param name="repeats">How often the image asks to repeat.</param>
    /// <returns>The image.</returns>
    private static MemoryStream OwnColors(int repeats)
    {
        const byte Extension = 0x21;
        const byte ApplicationLabel = 0xFF;
        const byte ApplicationLength = 11;
        const byte LoopLength = 3;
        const byte ControlLabel = 0xF9;
        const byte ControlLength = 4;
        const byte Transparent = 0x01;
        const byte LocalTable = 0x81;

        var builder = new GifBuilder().Header(1, 1, FourColorTable).ColorTable(TableColors)
            .Bytes(Extension, ApplicationLabel, ApplicationLength)
            .Text("NETSCAPE2.0")
            .Bytes(LoopLength, 1)
            .Number((ushort)repeats)
            .Bytes(0)
            .Bytes(Extension, ControlLabel, ControlLength, Transparent)
            .Number(1)
            .Bytes(0, 0)
            .Bytes(ImageSeparator)
            .Number(0)
            .Number(0)
            .Number(1)
            .Number(1)
            .Bytes(LocalTable)
            .ColorTable(TableColors)
            .Bytes(RowCodeSize);
        return builder.DataBlocks(GifCompressor.Compress([0], RowCodeSize)).Bytes(EndOfFile).ToStream();
    }
}
