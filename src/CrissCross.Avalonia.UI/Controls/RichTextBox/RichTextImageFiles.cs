// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers.Binary;
using System.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reads image files and checks images against the limits of the editor, before they are decoded.</summary>
internal static class RichTextImageFiles
{
    /// <summary>The size of the buffer used to read a stream.</summary>
    private const int BufferSize = 81_920;

    /// <summary>The bytes before the size of a PNG image: the signature, the length and the name of the first chunk.</summary>
    private const int PngWidthOffset = 16;

    /// <summary>The position of the height of a PNG image.</summary>
    private const int PngHeightOffset = 20;

    /// <summary>The number of bytes a PNG image needs to give its size.</summary>
    private const int PngHeaderLength = 24;

    /// <summary>The position of the width of a GIF image.</summary>
    private const int GifWidthOffset = 6;

    /// <summary>The position of the height of a GIF image.</summary>
    private const int GifHeightOffset = 8;

    /// <summary>The number of bytes a GIF image needs to give its size.</summary>
    private const int GifHeaderLength = 10;

    /// <summary>The position of the size of the information header of a bitmap.</summary>
    private const int BitmapInfoOffset = 14;

    /// <summary>The position of the width of a bitmap.</summary>
    private const int BitmapWidthOffset = 18;

    /// <summary>The position of the height of a bitmap.</summary>
    private const int BitmapHeightOffset = 22;

    /// <summary>The number of bytes a bitmap needs to give its size.</summary>
    private const int BitmapHeaderLength = 26;

    /// <summary>The size of the oldest bitmap information header, whose sizes are two bytes each.</summary>
    private const int BitmapCoreSize = 12;

    /// <summary>The position of the height in the oldest bitmap information header.</summary>
    private const int BitmapCoreHeightOffset = 20;

    /// <summary>The position of the name of the first chunk of a WebP image.</summary>
    private const int WebPChunkOffset = 12;

    /// <summary>The number of bytes a WebP image needs to give its size.</summary>
    private const int WebPHeaderLength = 30;

    /// <summary>The position of the width of a lossy WebP image.</summary>
    private const int WebPLossyWidthOffset = 26;

    /// <summary>The position of the height of a lossy WebP image.</summary>
    private const int WebPLossyHeightOffset = 28;

    /// <summary>The bits of a size in a lossy or lossless WebP image.</summary>
    private const int WebPSizeBits = 14;

    /// <summary>Selects the bits of a size in a lossy or lossless WebP image.</summary>
    private const int WebPSizeMask = (1 << WebPSizeBits) - 1;

    /// <summary>The position of the packed sizes of a lossless WebP image.</summary>
    private const int WebPLosslessOffset = 21;

    /// <summary>The position of the canvas width of an extended WebP image.</summary>
    private const int WebPCanvasWidthOffset = 24;

    /// <summary>The position of the canvas height of an extended WebP image.</summary>
    private const int WebPCanvasHeightOffset = 27;

    /// <summary>The bits in a byte.</summary>
    private const int BitsPerByte = 8;

    /// <summary>The bits in two bytes.</summary>
    private const int BitsPerTwoBytes = 16;

    /// <summary>The number of bytes of a JPEG marker, and of the length that follows it.</summary>
    private const int JpegMarkerLength = 2;

    /// <summary>The marker that starts each part of a JPEG image.</summary>
    private const byte JpegMarker = 0xFF;

    /// <summary>The position of the height in a JPEG frame part, counted from its marker.</summary>
    private const int JpegHeightOffset = 5;

    /// <summary>The position of the width in a JPEG frame part, counted from its marker.</summary>
    private const int JpegWidthOffset = 7;

    /// <summary>The number of bytes of a JPEG frame part up to its width.</summary>
    private const int JpegFrameLength = 9;

    /// <summary>Reads a file that is a regular file and no larger than a number of bytes.</summary>
    /// <param name="path">The file.</param>
    /// <param name="maximumBytes">The largest number of bytes.</param>
    /// <returns>
    /// The content, or <see langword="null"/> when the file does not exist, cannot be read, is a device or pipe, or is
    /// too large.
    /// </returns>
    internal static byte[]? Read(string path, long maximumBytes)
    {
        if (!IsRegularFile(path))
        {
            return null;
        }

        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var content = new MemoryStream();
            var buffer = new byte[BufferSize];
            var read = stream.Read(buffer);
            while (read != 0 && read <= maximumBytes - content.Length)
            {
                content.Write(buffer, 0, read);
                read = stream.Read(buffer);
            }

            return read == 0 ? content.ToArray() : null;
        }
        catch (Exception exception) when (IsReadFailure(exception))
        {
            return null;
        }
    }

    /// <summary>Checks whether an error means that a file could not be opened or read.</summary>
    /// <param name="exception">The error.</param>
    /// <returns>Whether the file is one to leave alone, rather than a fault to report.</returns>
    internal static bool IsReadFailure(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;

    /// <summary>Reads a stream up to a number of bytes, without trusting the length it reports.</summary>
    /// <param name="stream">The stream.</param>
    /// <param name="limit">The largest number of bytes.</param>
    /// <param name="cancellationToken">Stops the read.</param>
    /// <returns>The content, or <see langword="null"/> when the stream holds more.</returns>
    internal static async Task<byte[]?> ReadAsync(Stream stream, long limit, CancellationToken cancellationToken)
    {
        await using var content = new MemoryStream();
        var buffer = new byte[BufferSize];
        var read = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
        while (read != 0 && read <= limit - content.Length)
        {
            await content.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
            read = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return read == 0 ? content.ToArray() : null;
    }

    /// <summary>
    /// Determines whether a path names a file with content. A device, a pipe or a socket reports no length, and opening a pipe would
    /// wait for a writer.
    /// </summary>
    /// <param name="path">The path.</param>
    /// <returns><see langword="true"/> for a regular file, or a link to one, that is not empty.</returns>
    internal static bool IsRegularFile(string path)
    {
        try
        {
            var file = new FileInfo(path);
            if (file.Exists && file.LinkTarget is not null)
            {
                // A file with a link target always resolves to a file.
                file = (FileInfo)File.ResolveLinkTarget(path, returnFinalTarget: true)!;
            }

            return file.Exists && file.Length > 0;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Windows refuses to follow a file link that names a folder, and a system may refuse to follow others.
            return false;
        }
    }

    /// <summary>Determines whether an image is small enough to decode, from the sizes in its header.</summary>
    /// <param name="data">The image file.</param>
    /// <param name="maximumPixels">The most pixels.</param>
    /// <returns><see langword="false"/> when it has more pixels, or its size cannot be read.</returns>
    internal static bool CanDecode(ReadOnlySpan<byte> data, long maximumPixels) =>
        TryReadSize(data, out var width, out var height) && (width <= 0 || height <= maximumPixels / width);

    /// <summary>Reads the size of a PNG, JPEG, GIF, bitmap or WebP image from its header.</summary>
    /// <param name="data">The image file.</param>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <returns><see langword="true"/> when the header gives a size.</returns>
    internal static bool TryReadSize(ReadOnlySpan<byte> data, out long width, out long height)
    {
        width = 0;
        height = 0;
        if (data.StartsWith((ReadOnlySpan<byte>)[0x89, (byte)'P', (byte)'N', (byte)'G']))
        {
            return TryReadPng(data, out width, out height);
        }

        if (data.StartsWith("GIF"u8))
        {
            return TryReadGif(data, out width, out height);
        }

        if (data.StartsWith("BM"u8))
        {
            return TryReadBitmap(data, out width, out height);
        }

        return data.StartsWith("RIFF"u8)
            ? TryReadWebP(data, out width, out height)
            : data.StartsWith((ReadOnlySpan<byte>)[JpegMarker, 0xD8]) && TryReadJpeg(data, out width, out height);
    }

    /// <summary>Reads the size of a PNG image.</summary>
    /// <param name="data">The image file.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns><see langword="true"/> when the header is complete.</returns>
    private static bool TryReadPng(ReadOnlySpan<byte> data, out long width, out long height)
    {
        width = 0;
        height = 0;
        if (data.Length < PngHeaderLength)
        {
            return false;
        }

        width = BinaryPrimitives.ReadUInt32BigEndian(data[PngWidthOffset..]);
        height = BinaryPrimitives.ReadUInt32BigEndian(data[PngHeightOffset..]);
        return true;
    }

    /// <summary>Reads the size of a GIF image.</summary>
    /// <param name="data">The image file.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns><see langword="true"/> when the header is complete.</returns>
    private static bool TryReadGif(ReadOnlySpan<byte> data, out long width, out long height)
    {
        width = 0;
        height = 0;
        if (data.Length < GifHeaderLength)
        {
            return false;
        }

        width = BinaryPrimitives.ReadUInt16LittleEndian(data[GifWidthOffset..]);
        height = BinaryPrimitives.ReadUInt16LittleEndian(data[GifHeightOffset..]);
        return true;
    }

    /// <summary>Reads the size of a bitmap.</summary>
    /// <param name="data">The image file.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height, which is negative in the file when the rows run downwards.</param>
    /// <returns><see langword="true"/> when the header is complete.</returns>
    private static bool TryReadBitmap(ReadOnlySpan<byte> data, out long width, out long height)
    {
        width = 0;
        height = 0;
        if (data.Length < BitmapHeaderLength)
        {
            return false;
        }

        if (BinaryPrimitives.ReadInt32LittleEndian(data[BitmapInfoOffset..]) == BitmapCoreSize)
        {
            width = BinaryPrimitives.ReadUInt16LittleEndian(data[BitmapWidthOffset..]);
            height = BinaryPrimitives.ReadUInt16LittleEndian(data[BitmapCoreHeightOffset..]);
            return true;
        }

        width = Math.Abs((long)BinaryPrimitives.ReadInt32LittleEndian(data[BitmapWidthOffset..]));
        height = Math.Abs((long)BinaryPrimitives.ReadInt32LittleEndian(data[BitmapHeightOffset..]));
        return true;
    }

    /// <summary>Reads the size of a WebP image.</summary>
    /// <param name="data">The image file.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns><see langword="true"/> when the header is complete and its first chunk is known.</returns>
    private static bool TryReadWebP(ReadOnlySpan<byte> data, out long width, out long height)
    {
        width = 0;
        height = 0;
        if (data.Length < WebPHeaderLength)
        {
            return false;
        }

        var chunk = data.Slice(WebPChunkOffset, sizeof(uint));
        if (chunk.SequenceEqual("VP8 "u8))
        {
            width = BinaryPrimitives.ReadUInt16LittleEndian(data[WebPLossyWidthOffset..]) & WebPSizeMask;
            height = BinaryPrimitives.ReadUInt16LittleEndian(data[WebPLossyHeightOffset..]) & WebPSizeMask;
            return true;
        }

        if (chunk.SequenceEqual("VP8L"u8))
        {
            var sizes = BinaryPrimitives.ReadUInt32LittleEndian(data[WebPLosslessOffset..]);
            width = (sizes & WebPSizeMask) + 1;
            height = ((sizes >> WebPSizeBits) & WebPSizeMask) + 1;
            return true;
        }

        if (!chunk.SequenceEqual("VP8X"u8))
        {
            return false;
        }

        width = ReadCanvasSize(data[WebPCanvasWidthOffset..]);
        height = ReadCanvasSize(data[WebPCanvasHeightOffset..]);
        return true;
    }

    /// <summary>Reads a three byte canvas size, which is stored less one.</summary>
    /// <param name="data">The bytes.</param>
    /// <returns>The size.</returns>
    private static long ReadCanvasSize(ReadOnlySpan<byte> data) =>
        (data[0] | (data[1] << BitsPerByte) | (data[2] << BitsPerTwoBytes)) + 1L;

    /// <summary>Reads the size of a JPEG image from its first frame part.</summary>
    /// <param name="data">The image file.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns><see langword="true"/> when a frame part is found.</returns>
    private static bool TryReadJpeg(ReadOnlySpan<byte> data, out long width, out long height)
    {
        width = 0;
        height = 0;
        var position = JpegMarkerLength;
        while (position + JpegFrameLength <= data.Length && data[position] == JpegMarker)
        {
            var kind = data[position + 1];
            if (IsJpegFrame(kind))
            {
                height = BinaryPrimitives.ReadUInt16BigEndian(data[(position + JpegHeightOffset)..]);
                width = BinaryPrimitives.ReadUInt16BigEndian(data[(position + JpegWidthOffset)..]);
                return true;
            }

            // A marker may be padded with more marker bytes. Any other part gives its own length.
            position += kind == JpegMarker ? 1 : JpegMarkerLength + BinaryPrimitives.ReadUInt16BigEndian(data[(position + JpegMarkerLength)..]);
        }

        return false;
    }

    /// <summary>Determines whether a JPEG part describes a frame.</summary>
    /// <param name="kind">The part.</param>
    /// <returns><see langword="true"/> for a start of frame.</returns>
    private static bool IsJpegFrame(byte kind) => kind is >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC);
}
