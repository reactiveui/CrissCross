// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decompression;
using Windows.Foundation;
using ImpossibleCodeSizeException = CrissCross.Reactive.WinUI.UI.Controls.Decoding.GifDecoderException;
using Size = Windows.Foundation.Size;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decompression;
using Windows.Foundation;
using ImpossibleCodeSizeException = CrissCross.WinUI.UI.Controls.Decoding.GifDecoderException;
using Size = Windows.Foundation.Size;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decompression;
using ImpossibleCodeSizeException = System.ArgumentOutOfRangeException;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decompression;
using ImpossibleCodeSizeException = System.ArgumentOutOfRangeException;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the decoder against a plain GIF compressor.</summary>
#if CRISSCROSS_WINUI
public sealed class LzwDecompressStreamPropertyTests
#else
public sealed partial class LzwDecompressStreamPropertyTests
#endif
{
    /// <summary>The smallest code size the GIF specification allows.</summary>
    private const int SmallestCodeSize = 2;

    /// <summary>The code size of 8-bit images.</summary>
    private const int ByteCodeSize = 8;

    /// <summary>The longest generated frame.</summary>
    private const int LongestFrame = 600;

    /// <summary>The largest generated read.</summary>
    private const int LargestRead = 64;

    /// <summary>Spare room that shows extra decoded bytes.</summary>
    private const int SpareBytes = 8;

    /// <summary>The longest generated damaged data.</summary>
    private const int LongestDamagedData = 64;

    /// <summary>The size of the buffer damaged data is read into.</summary>
    private const int DamagedBufferSize = 256;

    /// <summary>The smallest code size that leaves no room for the control codes.</summary>
    private const int FirstTooLargeCodeSize = 12;

    /// <summary>The length of the buffer used to check ranges.</summary>
    private const int RangeBufferLength = 4;

    /// <summary>The largest generated offset or count.</summary>
    private const int LargestRange = 8;

    /// <summary>The most bytes one code can stand for, the size of the code table.</summary>
    private const int LongestSequence = 4096;

    /// <summary>Generates a code size and data whose values fit in it. Few values give long repeats.</summary>
    private static readonly Gen<IndexedFrame> Frames = Gen.Int[SmallestCodeSize, ByteCodeSize].SelectMany(static size =>
        Gen.Int[0, SmallestCodeSize + 1].SelectMany(pick => pick == 0 ? Gen.Int[0, 1] : Gen.Int[0, (1 << size) - 1])
            .Select(static value => (byte)value)
            .Array[0, LongestFrame]
            .Select(data => new IndexedFrame(size, data)));

    /// <summary>Verifies compressed data decodes to the original, however it is read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_ReversesCompression()
    {
        Gen.Select(Frames, Gen.Int[1, LargestRead], Drawn.Of).Sample(static (frame, chunk) =>
        {
            using var stream = new LzwDecompressStream(GifCompressor.Compress(frame.Data, frame.Size), frame.Size);
            var result = new byte[frame.Data.Length + SpareBytes];
            var total = 0;
            int read;
            while ((read = stream.Read(result, total, Math.Min(chunk, result.Length - total))) > 0)
            {
                total += read;
            }

            return result.AsSpan(0, total).SequenceEqual(frame.Data);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies reading into memory gives what reading into an array gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_IntoMemory_ReversesCompression()
    {
        Gen.Select(Frames, Gen.Int[1, LargestRead], Drawn.Of).Sample(static (frame, chunk) =>
        {
            using var stream = new LzwDecompressStream(GifCompressor.Compress(frame.Data, frame.Size), frame.Size);
            var result = new byte[frame.Data.Length + SpareBytes];
            var total = 0;
            int read;
            while ((read = stream.Read(result.AsSpan(total, Math.Min(chunk, result.Length - total)))) > 0)
            {
                total += read;
            }

            return result.AsSpan(0, total).SequenceEqual(frame.Data);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a disposed stream is not read, and can be disposed again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_EndsReading()
    {
        var stream = new LzwDecompressStream([], ByteCodeSize);
        await stream.DisposeAsync();
        await stream.DisposeAsync();

        await Assert.That(() => stream.Read(new byte[1], 0, 1)).Throws<ObjectDisposedException>();
    }

    /// <summary>Verifies one bit data, whose code width grows right after the control codes, decodes to the original.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_OfTheSmallestStartingSize_ReversesCompression()
    {
        Gen.Int[0, 1].Select(static value => (byte)value).Array[0, LongestFrame].Sample(static data =>
        {
            using var stream = new LzwDecompressStream(GifCompressor.Compress(data, 1), 1);
            var result = new byte[data.Length + SpareBytes];
            var total = 0;
            int read;
            while ((read = stream.Read(result, total, result.Length - total)) > 0)
            {
                total += read;
            }

            return result.AsSpan(0, total).SequenceEqual(data);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a code size of one is read as browsers read it: three bits wide from the second index on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_DecodesACodeSizeOfOne()
    {
        // Clear (2 bits), index 1 (2 bits), index 0 (3 bits), the new code for "10" (3 bits), end (3 bits).
        byte[] compressed = [0x06, 0x0E];
        byte[] expected = [1, 0, 1, 0];
        await using var stream = new LzwDecompressStream(compressed, 1);
        await using var decoded = new MemoryStream();

        await stream.CopyToAsync(decoded);

        await Assert.That(decoded.ToArray().AsSpan().SequenceEqual(expected)).IsTrue();
    }

    /// <summary>Verifies damaged data gives bytes or says it is damaged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_WithDamagedData_ThrowsOnlyInvalidData()
    {
        Gen.Select(Gen.Byte.Array[0, LongestDamagedData], Gen.Int[SmallestCodeSize, ByteCodeSize], Drawn.Of).Sample(static (data, size) =>
        {
            using var stream = new LzwDecompressStream(data, size);
            var buffer = new byte[DamagedBufferSize];
            try
            {
                return stream.Read(buffer, 0, buffer.Length) <= buffer.Length;
            }
            catch (InvalidDataException)
            {
                return true;
            }
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a code size that leaves no room for the control codes is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_WithAnImpossibleCodeSize_Throws()
    {
        Gen.OneOf(Gen.Int[int.MinValue, 0], Gen.Int[FirstTooLargeCodeSize, int.MaxValue]).Sample(static size =>
        {
            try
            {
                using var stream = new LzwDecompressStream([], size);
                return false;
            }
            catch (ImpossibleCodeSizeException)
            {
                return true;
            }
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a range outside the buffer is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_OutsideTheBuffer_Throws()
    {
        Gen.Select(Gen.Int[-RangeBufferLength, LargestRange], Gen.Int[-RangeBufferLength, LargestRange], Drawn.Of)
            .Where(static (offset, count) => offset < 0 || count < 0 || offset + count > RangeBufferLength)
            .Sample(static (offset, count) =>
            {
                using var stream = new LzwDecompressStream([], ByteCodeSize);
                try
                {
                    _ = stream.Read(new byte[RangeBufferLength], offset, count);
                    return false;
                }
                catch (ArgumentException)
                {
                    return true;
                }
            });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the stream only reads forward.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stream_OnlyReads()
    {
        Gen.Long.Sample(static value =>
        {
            using var stream = new LzwDecompressStream([], ByteCodeSize);
            stream.Flush();
            return stream is { CanRead: true, CanSeek: false, CanWrite: false }
                && Refuses(() => stream.Length)
                && Refuses(() => stream.Position)
                && Refuses(() => stream.Position = value)
                && Refuses(() => stream.Seek(value, SeekOrigin.Begin))
                && Refuses(() =>
                {
                    stream.SetLength(value);
                    return value;
                })
                && Refuses(() =>
                {
                    stream.Write([], 0, 0);
                    return value;
                });
        });

        await Task.CompletedTask;
    }

    /// <summary>
    /// Verifies data with no stop code ends with its bits: each code is at least one bit wider than the code size and
    /// yields at most one table entry.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_WithoutAStopCode_EndsWithTheData()
    {
        Gen.Select(Gen.Int[0, LongestDamagedData], Gen.Int[SmallestCodeSize, ByteCodeSize], Drawn.Of).Sample(static (length, size) =>
        {
            using var stream = new LzwDecompressStream(new byte[length], size);
            var codes = length * ByteCodeSize / (size + 1);
            return Drain(stream, (long)codes * LongestSequence) <= (long)codes * LongestSequence;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the hostile inputs of one byte and a thousand bytes of zeros decode to a small result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_OfZeros_Ends()
    {
        const int Long = 1000;
        const int Bound = Long * LongestSequence;
        await using var single = new LzwDecompressStream(new byte[1], ByteCodeSize);
        await using var many = new LzwDecompressStream(new byte[Long], ByteCodeSize);

        await Assert.That(Drain(single, Bound)).IsEqualTo(0L);
        await Assert.That(Drain(many, Bound)).IsBetween(1L, (long)Bound);
    }

    /// <summary>Reads a stream to its end, giving up once it passes a limit.</summary>
    /// <param name="stream">The stream.</param>
    /// <param name="limit">The most bytes to accept.</param>
    /// <returns>The number of bytes read, which is above the limit when the stream did not stop.</returns>
    private static long Drain(Stream stream, long limit)
    {
        var buffer = new byte[DamagedBufferSize];
        var total = 0L;
        int read;
        while (total <= limit && (read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            total += read;
        }

        return total;
    }

    /// <summary>Says whether an operation is not supported.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>True when it throws <see cref="NotSupportedException"/>.</returns>
    private static bool Refuses(Func<long> operation)
    {
        try
        {
            _ = operation();
            return false;
        }
        catch (NotSupportedException)
        {
            return true;
        }
    }

    /// <summary>The data of a frame.</summary>
    /// <param name="Size">The code size.</param>
    /// <param name="Data">The colour indexes.</param>
    private readonly record struct IndexedFrame(int Size, byte[] Data);
}
