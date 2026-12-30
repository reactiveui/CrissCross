// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Builds small animated GIF images.</summary>
internal static class TestAnimation
{
    /// <summary>The width and height of an image.</summary>
    internal const int Side = 2;

    /// <summary>The packed screen field: a global table of four colors.</summary>
    private const byte FourColorTable = 0x81;

    /// <summary>The number of colors in the table.</summary>
    private const int Colors = 4;

    /// <summary>The block introducer of an extension.</summary>
    private const byte Introducer = 0x21;

    /// <summary>The label of a graphic control extension.</summary>
    private const byte ControlLabel = 0xF9;

    /// <summary>The length of a graphic control extension.</summary>
    private const byte ControlLength = 4;

    /// <summary>The image separator.</summary>
    private const byte Separator = 0x2C;

    /// <summary>The smallest code size.</summary>
    private const byte CodeSize = 2;

    /// <summary>The end of the file.</summary>
    private const byte Trailer = 0x3B;

    /// <summary>Creates an animation.</summary>
    /// <param name="frames">The number of frames.</param>
    /// <param name="delay">The time each frame shows, in hundredths of a second.</param>
    /// <returns>A seekable stream holding the image.</returns>
    internal static MemoryStream Create(int frames, ushort delay)
    {
        var builder = new GifBuilder().Header(Side, Side, FourColorTable).ColorTable(Colors);
        for (var i = 0; i < frames; i++)
        {
            byte[] pixels = [(byte)(i % Colors), 0, 0, (byte)(i % Colors)];
            _ = builder.Bytes(Introducer, ControlLabel, ControlLength, 0).Number(delay).Bytes(0, 0)
                .Bytes(Separator).Number(0).Number(0).Number(Side).Number(Side).Bytes(0)
                .Bytes(CodeSize)
                .DataBlocks(GifCompressor.Compress(pixels, CodeSize));
        }

        return builder.Bytes(Trailer).ToStream();
    }
}
