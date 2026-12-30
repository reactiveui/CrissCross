// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Writes the blocks of a GIF file for the decoder tests.</summary>
[DebuggerDisplay("GifBuilder: {Length} bytes")]
internal sealed class GifBuilder
{
    /// <summary>The longest data sub block.</summary>
    private const int LongestBlock = 255;

    /// <summary>The number of bytes of each color.</summary>
    private const int ColorByteCount = 3;

    /// <summary>The bits in a byte.</summary>
    private const int ByteBits = 8;

    /// <summary>The file under construction.</summary>
    private readonly List<byte> _bytes = [];

    /// <summary>Gets the number of bytes written.</summary>
    internal long Length => _bytes.Count;

    /// <summary>Writes raw bytes.</summary>
    /// <param name="values">The bytes.</param>
    /// <returns>This builder.</returns>
    internal GifBuilder Bytes(params byte[] values)
    {
        _bytes.AddRange(values);
        return this;
    }

    /// <summary>Writes ASCII text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>This builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal GifBuilder Text(string text) => Bytes(Encoding.ASCII.GetBytes(text));

    /// <summary>Writes a little endian 16 bit number.</summary>
    /// <param name="value">The number.</param>
    /// <returns>This builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal GifBuilder Number(ushort value) => Bytes((byte)value, (byte)(value >> ByteBits));

    /// <summary>Writes the signature, version and screen description.</summary>
    /// <param name="width">The screen width.</param>
    /// <param name="height">The screen height.</param>
    /// <param name="packed">The packed flags.</param>
    /// <param name="background">The background color index.</param>
    /// <param name="aspect">The pixel aspect ratio byte.</param>
    /// <returns>This builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal GifBuilder Header(ushort width, ushort height, byte packed, byte background = 0, byte aspect = 0) =>
        Text("GIF89a").Number(width).Number(height).Bytes(packed, background, aspect);

    /// <summary>Writes a color table whose colors count up from zero.</summary>
    /// <param name="size">The number of colors.</param>
    /// <returns>This builder.</returns>
    internal GifBuilder ColorTable(int size)
    {
        var table = new byte[size * ColorByteCount];
        for (var i = 0; i < table.Length; i++)
        {
            table[i] = (byte)i;
        }

        return Bytes(table);
    }

    /// <summary>Writes data as sub blocks ending with the terminator.</summary>
    /// <param name="data">The data.</param>
    /// <returns>This builder.</returns>
    internal GifBuilder DataBlocks(byte[] data)
    {
        for (var offset = 0; offset < data.Length; offset += LongestBlock)
        {
            var count = Math.Min(LongestBlock, data.Length - offset);
            _ = Bytes((byte)count);
            _bytes.AddRange(data.AsSpan(offset, count));
        }

        return Bytes(0);
    }

    /// <summary>Writes one frame of one row.</summary>
    /// <param name="disposal">The disposal method.</param>
    /// <param name="left">The first column the frame covers.</param>
    /// <param name="indexes">The color index of each pixel.</param>
    /// <returns>This builder.</returns>
    internal GifBuilder Frame(GifFrameDisposalMethod disposal, ushort left, byte[] indexes)
    {
        const byte Introducer = 0x21;
        const byte ControlLabel = 0xF9;
        const byte ControlLength = 4;
        const byte Separator = 0x2C;
        const byte CodeSize = 2;
        const int DisposalShift = CodeSize;
        return Bytes(Introducer, ControlLabel, ControlLength, (byte)((int)disposal << DisposalShift))
            .Number(1)
            .Bytes(0, 0)
            .Bytes(Separator)
            .Number(left)
            .Number(0)
            .Number((ushort)indexes.Length)
            .Number(1)
            .Bytes(0, CodeSize)
            .DataBlocks(GifCompressor.Compress(indexes, CodeSize));
    }

    /// <summary>Gets the file as a stream at its start.</summary>
    /// <returns>The stream.</returns>
    internal MemoryStream ToStream() => new([.. _bytes]);
}
