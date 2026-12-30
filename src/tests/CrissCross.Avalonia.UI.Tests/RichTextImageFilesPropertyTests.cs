// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers.Binary;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the sizes read from image headers, and that files and streams are never read past their limit.</summary>
public sealed class RichTextImageFilesPropertyTests
{
    /// <summary>The number of files to write.</summary>
    private const int Files = 40;

    /// <summary>The longest generated content.</summary>
    private const int LongestContent = 200_000;

    /// <summary>The largest size a WebP image writes in fourteen bits.</summary>
    private const int LargestPacked = 1 << 14;

    /// <summary>The largest size an extended WebP image writes in three bytes.</summary>
    private const int LargestCanvas = 1 << 24;

    /// <summary>The width of a two byte size.</summary>
    private const int Short = sizeof(ushort);

    /// <summary>The width of a four byte size.</summary>
    private const int Whole = sizeof(int);

    /// <summary>The number of bytes of a size in an extended WebP image.</summary>
    private const int CanvasSize = 3;

    /// <summary>The position of the width in the information header of a bitmap.</summary>
    private const int BitmapSize = 18;

    /// <summary>The position of the packed sizes of a lossless WebP image.</summary>
    private const int LosslessSizes = 21;

    /// <summary>The bits of a size in a lossless WebP image.</summary>
    private const int PackedBits = 14;

    /// <summary>The position of the canvas width in an extended WebP image.</summary>
    private const int CanvasStart = 24;

    /// <summary>The start of a JPEG image, with one part before its frame.</summary>
    private static readonly byte[] JpegStart = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x04, 0x01, 0x02];

    /// <summary>The length and precision of a JPEG frame part.</summary>
    private static readonly byte[] JpegFrameHeader = [0x00, 0x08, 0x08];

    /// <summary>The kinds of header an image can start with.</summary>
    private static readonly Gen<Drawn<byte[], long, long>> Header = Gen.OneOf(
        Gen.Select(Gen.UInt, Gen.UInt, static (w, h) => Drawn.Of(Png(w, h), (long)w, (long)h)),
        Gen.Select(Gen.UShort, Gen.UShort, static (w, h) => Drawn.Of(Gif(w, h), (long)w, (long)h)),
        Gen.Select(Gen.UShort, Gen.UShort, static (w, h) => Drawn.Of(CoreBitmap(w, h), (long)w, (long)h)),
        Gen.Select(Gen.Int, Gen.Int, static (w, h) => Drawn.Of(Bitmap(w, h), Math.Abs((long)w), Math.Abs((long)h))),
        Gen.Select(Gen.Int[0, LargestPacked - 1], Gen.Int[0, LargestPacked - 1], static (w, h) => Drawn.Of(LossyWebP(w, h), (long)w, (long)h)),
        Gen.Select(Gen.Int[1, LargestPacked], Gen.Int[1, LargestPacked], static (w, h) => Drawn.Of(LosslessWebP(w, h), (long)w, (long)h)),
        Gen.Select(Gen.Int[1, LargestCanvas], Gen.Int[1, LargestCanvas], static (w, h) => Drawn.Of(ExtendedWebP(w, h), (long)w, (long)h)),
        Gen.Select(Gen.UShort, Gen.UShort, Gen.OneOf<byte>(0xC0, 0xC2, 0xCF), Gen.Int[0, 3], static (w, h, frame, filler) => Drawn.Of(Jpeg(w, h, frame, filler), (long)w, (long)h)));

    /// <summary>Verifies the size in a header is read, and an image is accepted exactly when its pixels are within the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderSize_DecidesWhatIsDecoded()
    {
        Gen.Select(Header, Gen.Long[0, long.MaxValue - 1], Drawn.Of).Sample(static (header, other) =>
        {
            var (data, width, height) = header;
            if (!RichTextImageFiles.TryReadSize(data, out var readWidth, out var readHeight) || readWidth != width || readHeight != height)
            {
                return false;
            }

            var pixels = (Int128)width * height;
            var fits = pixels > 0 && pixels <= long.MaxValue;
            var atLimit = !fits || RichTextImageFiles.CanDecode(data, (long)pixels);
            var onePast = !fits || !RichTextImageFiles.CanDecode(data, (long)pixels - 1);
            return atLimit && onePast && RichTextImageFiles.CanDecode(data, other) == (pixels <= other);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a header that is cut short gives no size, so the image is not decoded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CutHeader_GivesNoSize()
    {
        Gen.Select(Header, Gen.Int[0, 1000], Drawn.Of).Sample(static (header, at) =>
        {
            var data = header.First.AsSpan(0, at % header.First.Length);
            return !RichTextImageFiles.TryReadSize(data, out _, out _) || IsComplete(header.First, data.Length);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies bytes that are no known image are not decoded.</summary>
    /// <param name="start">The bytes.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("not an image at all, whatever it is")]
    [Arguments("RIFF0000WEBPXXXX00000000000000000000")]
    public async Task UnknownContent_IsNotDecoded(string start) =>
        await Assert.That(RichTextImageFiles.CanDecode(System.Text.Encoding.ASCII.GetBytes(start), long.MaxValue)).IsFalse();

    /// <summary>Verifies a JPEG image whose parts end before a frame gives no size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task JpegWithoutFrame_GivesNoSize()
    {
        byte[] ends = [0xFF, 0xD8, 0xFF, 0xC4, 0, 2, 0, 0, 0, 0, 0, 0, 0];
        byte[] overruns = [0xFF, 0xD8, 0xFF, 0xE0, 0xFF, 0xFF, 0, 0, 0, 0, 0];

        await Assert.That(RichTextImageFiles.CanDecode(ends, long.MaxValue)).IsFalse();
        await Assert.That(RichTextImageFiles.CanDecode(overruns, long.MaxValue)).IsFalse();
    }

    /// <summary>Verifies a file or stream is read whole exactly when it is within the limit, however many bytes each read gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task Content_IsReadUpToTheLimit() =>
        Gen.Select(Gen.Int[1, LongestContent], Gen.Int[1, LongestContent], Gen.Int[1, LongestContent], Drawn.Of).SampleAsync(
            static async sizes =>
            {
                var (length, limit, chunk) = sizes;
                var data = new byte[length];
                data[^1] = 1;
                var path = Path.Combine(Path.GetTempPath(), $"crisscross-image-{Guid.NewGuid():N}");
                var link = $"{path}-link";
                try
                {
                    await File.WriteAllBytesAsync(path, data);
                    _ = File.CreateSymbolicLink(link, path);
                    await using var stream = new SlowStream(data, chunk);
                    var fromStream = await RichTextImageFiles.ReadAsync(stream, limit, CancellationToken.None);
                    var fromFile = RichTextImageFiles.Read(path, limit);
                    var fromLink = RichTextImageFiles.Read(link, limit);
                    return length <= limit
                        ? Same(fromStream, data) && Same(fromFile, data) && Same(fromLink, data)
                        : fromStream is null && fromFile is null && fromLink is null;
                }
                finally
                {
                    File.Delete(link);
                    File.Delete(path);
                }
            },
            iter: Files);

    /// <summary>Verifies only a file with content is read: not a missing or empty file, a folder or a link to nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherPaths_AreNotRead()
    {
        var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"crisscross-image-{Guid.NewGuid():N}")).FullName;
        try
        {
            var empty = Path.Combine(folder, "empty");
            await File.WriteAllBytesAsync(empty, []);
            var dangling = Path.Combine(folder, "dangling");
            _ = File.CreateSymbolicLink(dangling, Path.Combine(folder, "gone"));
            var toFolder = Path.Combine(folder, "to-folder");
            _ = File.CreateSymbolicLink(toFolder, folder);

            string[] paths = [empty, dangling, toFolder, folder, Path.Combine(folder, "missing")];
            foreach (var path in paths)
            {
                await Assert.That(RichTextImageFiles.Read(path, long.MaxValue)).IsNull();
            }
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>Determines whether two contents are the same.</summary>
    /// <param name="read">The content read.</param>
    /// <param name="data">The content written.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    private static bool Same(byte[]? read, byte[] data) => read is not null && read.AsSpan().SequenceEqual(data);

    /// <summary>Determines whether the start of a header is enough to give its size.</summary>
    /// <param name="data">The whole header.</param>
    /// <param name="length">The length of the start.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsComplete(byte[] data, int length) => RichTextImageFiles.TryReadSize(data.AsSpan(0, length), out var w, out var h)
        && RichTextImageFiles.TryReadSize(data, out var width, out var height)
        && w == width
        && h == height;

    /// <summary>Writes the header of a PNG image.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The header.</returns>
    private static byte[] Png(uint width, uint height)
    {
        byte[] data = [0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10, 0, 0, 0, 13, (byte)'I', (byte)'H', (byte)'D', (byte)'R', 0, 0, 0, 0, 0, 0, 0, 0];
        BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(data.Length - Whole - Whole), width);
        BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(data.Length - Whole), height);
        return data;
    }

    /// <summary>Writes the header of a GIF image.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The header.</returns>
    private static byte[] Gif(ushort width, ushort height)
    {
        byte[] data = [(byte)'G', (byte)'I', (byte)'F', (byte)'8', (byte)'9', (byte)'a', 0, 0, 0, 0];
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(data.Length - Short - Short), width);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(data.Length - Short), height);
        return data;
    }

    /// <summary>Writes the header of a bitmap with the old information header.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The header.</returns>
    private static byte[] CoreBitmap(ushort width, ushort height)
    {
        // The signature, the file header, then an information header of 12 bytes.
        byte[] data = [(byte)'B', (byte)'M', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 12, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(BitmapSize), width);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(BitmapSize + Short), height);
        return data;
    }

    /// <summary>Writes the header of a bitmap.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The header.</returns>
    private static byte[] Bitmap(int width, int height)
    {
        byte[] data = [(byte)'B', (byte)'M', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 40, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(BitmapSize), width);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(BitmapSize + Whole), height);
        return data;
    }

    /// <summary>Writes the start of a WebP image.</summary>
    /// <param name="chunk">The name of the first chunk.</param>
    /// <returns>The header, with room for the sizes.</returns>
    private static byte[] WebP(string chunk) =>
        [.. "RIFF\0\0\0\0WEBP"u8, .. System.Text.Encoding.ASCII.GetBytes(chunk), .. new byte[14]];

    /// <summary>Writes the header of a lossy WebP image.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The header.</returns>
    private static byte[] LossyWebP(int width, int height)
    {
        var data = WebP("VP8 ");
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(data.Length - Short - Short), (ushort)width);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(data.Length - Short), (ushort)height);
        return data;
    }

    /// <summary>Writes the header of a lossless WebP image.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The header.</returns>
    private static byte[] LosslessWebP(int width, int height)
    {
        var data = WebP("VP8L");

        // A signature byte, then both sizes less one in fourteen bits each.
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(LosslessSizes), (uint)((width - 1) | ((height - 1) << PackedBits)));
        return data;
    }

    /// <summary>Writes the header of an extended WebP image.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The header.</returns>
    private static byte[] ExtendedWebP(int width, int height)
    {
        var data = WebP("VP8X");
        Span<byte> bytes = stackalloc byte[Whole];
        BinaryPrimitives.WriteInt32LittleEndian(bytes, width - 1);
        bytes[..CanvasSize].CopyTo(data.AsSpan(CanvasStart));
        BinaryPrimitives.WriteInt32LittleEndian(bytes, height - 1);
        bytes[..CanvasSize].CopyTo(data.AsSpan(CanvasStart + CanvasSize));
        return data;
    }

    /// <summary>Writes the header of a JPEG image.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="frame">The kind of frame.</param>
    /// <param name="filler">The number of marker bytes that pad the frame marker.</param>
    /// <returns>The header.</returns>
    private static byte[] Jpeg(ushort width, ushort height, byte frame, int filler)
    {
        var padding = new byte[filler];
        padding.AsSpan().Fill(0xFF);
        var size = new byte[Short + Short];
        BinaryPrimitives.WriteUInt16BigEndian(size, height);
        BinaryPrimitives.WriteUInt16BigEndian(size.AsSpan(Short), width);
        return [.. JpegStart, .. padding, 0xFF, frame, .. JpegFrameHeader, .. size];
    }

    /// <summary>A stream that gives a few bytes at each read and does not know its length.</summary>
    /// <param name="data">The content.</param>
    /// <param name="chunk">The most bytes of one read.</param>
    private sealed class SlowStream(byte[] data, int chunk) : MemoryStream(data)
    {
        /// <inheritdoc/>
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            base.ReadAsync(buffer[..Math.Min(buffer.Length, chunk)], cancellationToken);
    }
}
