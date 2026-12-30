// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decompression;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
namespace CrissCross.WPF.UI.Controls.Decompression;
#endif

/// <summary>A position in packed GIF codes, which are read from the least significant bit first.</summary>
/// <param name="BytePosition">The offset of the first byte in the current read window, or -1 before the first read.</param>
/// <param name="BitPosition">The number of bits consumed from the current read window.</param>
/// <param name="CurrentValue">The unread bits of the current window, shifted down to start at bit zero.</param>
internal readonly record struct BitReader(int BytePosition, int BitPosition, int CurrentValue)
{
    /// <summary>The number of bits in the local read window.</summary>
    private const int ReadWindowBitCount = 32;

    /// <summary>The number of bytes in the local read window.</summary>
    private const int ReadWindowByteCount = 4;

    /// <summary>The byte shift for bit-to-byte conversion.</summary>
    private const int ByteShift = 3;

    /// <summary>The byte-aligned bit position mask.</summary>
    private const int ByteAlignedBitPositionMask = 0x07;

    /// <summary>Gets the position before the first code.</summary>
    internal static BitReader Start => new(-1, 0, -1);

    /// <summary>Reads the next packed code.</summary>
    /// <param name="reader">The position to read from.</param>
    /// <param name="buffer">The bytes containing the packed codes.</param>
    /// <param name="bitCount">The code width in bits. GIF codes are at most 12 bits wide.</param>
    /// <param name="next">The position after the code, or <paramref name="reader"/> when no code is left.</param>
    /// <returns>The bits as a nonnegative integer, or -1 when fewer bits than that are left.</returns>
    internal static int ReadBits(in BitReader reader, ReadOnlySpan<byte> buffer, int bitCount, out BitReader next)
    {
        var (bytePosition, bitPosition, currentValue) = reader;

        // Data without a stop code must still end, so nothing is read past the last byte.
        var consumed = bytePosition < 0 ? 0L : ((long)bytePosition << ByteShift) + bitPosition;
        if (consumed + bitCount > (long)buffer.Length << ByteShift)
        {
            next = reader;
            return -1;
        }

        // The following code assumes it's running on a little-endian architecture.
        // It's probably safe to assume it will always be the case, because:
        // - Windows only supports little-endian architectures: x86/x64 and ARM (which supports
        //   both endiannesses, but Windows on ARM is always in little-endian mode)
        // - No platforms other than Windows support XAML applications
        // If the situation changes, this code will have to be updated.
        if (bytePosition == -1)
        {
            bytePosition = 0;
            bitPosition = 0;
            currentValue = ReadInt32(buffer, bytePosition);
        }
        else if (bitCount > ReadWindowBitCount - bitPosition)
        {
            bytePosition += bitPosition >> ByteShift;
            bitPosition &= ByteAlignedBitPositionMask;
            currentValue = ReadInt32(buffer, bytePosition) >> bitPosition;
        }

        next = new(bytePosition, bitPosition + bitCount, currentValue >> bitCount);
        return currentValue & ((1 << bitCount) - 1);
    }

    /// <summary>Loads up to four bytes at a byte offset, least significant byte first.</summary>
    /// <param name="buffer">The bytes to load from.</param>
    /// <param name="bytePosition">The offset of the first byte.</param>
    /// <returns>The packed window, with missing bytes left as zero.</returns>
    private static int ReadInt32(ReadOnlySpan<byte> buffer, int bytePosition)
    {
        var value = 0;
        for (var i = 0; i < ReadWindowByteCount; i++)
        {
            if (bytePosition + i >= buffer.Length)
            {
                break;
            }

            value |= buffer[bytePosition + i] << (i << ByteShift);
        }

        return value;
    }
}
