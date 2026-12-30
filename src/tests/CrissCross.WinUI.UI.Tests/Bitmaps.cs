// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers.Binary;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Writes small bitmap files for the picture tests.</summary>
internal static class Bitmaps
{
    /// <summary>The size of the two headers.</summary>
    private const int HeaderSize = 54;

    /// <summary>The bytes of one pixel.</summary>
    private const int PixelSize = 4;

    /// <summary>Makes a black 32-bit bitmap.</summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <returns>The file.</returns>
    internal static byte[] Make(int width, int height)
    {
        const int SizeAt = 2;
        const int OffsetAt = 10;
        const int InfoAt = 14;
        const int InfoSize = 40;
        const int WidthAt = 18;
        const int HeightAt = 22;
        const int PlanesAt = 26;
        const int DepthAt = 28;
        const int Depth = 32;
        var file = new byte[HeaderSize + (width * height * PixelSize)];
        file[0] = (byte)'B';
        file[1] = (byte)'M';
        BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(SizeAt), file.Length);
        BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(OffsetAt), HeaderSize);
        BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(InfoAt), InfoSize);
        BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(WidthAt), width);
        BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(HeightAt), height);
        BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(PlanesAt), 1);
        BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(DepthAt), Depth);
        return file;
    }
}
