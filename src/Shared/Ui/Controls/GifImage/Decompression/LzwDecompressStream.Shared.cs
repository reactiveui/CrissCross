// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Buffer = System.Buffer;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Threading;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#elif CRISSCROSS_WINUI
using System.Threading;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Controls.Decompression;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
namespace CrissCross.WPF.UI.Controls.Decompression;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public sealed partial class LzwDecompressStream
{
    /// <inheritdoc />
    public override bool CanRead => true;

    /// <inheritdoc />
    public override bool CanSeek => false;

    /// <inheritdoc />
    public override bool CanWrite => false;

    /// <inheritdoc />
    public override long Length => throw new NotSupportedException();

    /// <inheritdoc />
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    /// <inheritdoc />
    public override void Flush() { }

    /// <inheritdoc />
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    /// <inheritdoc />
    public override void SetLength(long value) => throw new NotSupportedException();

    /// <summary>Rejects writes to the decompression stream.</summary>
    /// <param name="buffer">The input array. This method does not read it.</param>
    /// <param name="offset">The start index. This method does not use it.</param>
    /// <param name="count">The number of bytes to write. This method does not use it.</param>
    /// <exception cref="NotSupportedException">The decompression stream does not accept writes.</exception>
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    /// <summary>Fills as much of the requested buffer range as possible from a decoded sequence.</summary>
    /// <param name="sequence">The decoded bytes to copy. Must not be null.</param>
    /// <param name="buffer">The array that receives the decoded bytes.</param>
    /// <param name="offset">The zero-based start of the requested range in the array.</param>
    /// <param name="count">The maximum number of bytes the range can receive.</param>
    /// <param name="read">The count written so far. The method adds the copied byte count to it.</param>
    /// <returns>A copy of the bytes that did not fit, or null if all bytes fit.</returns>
    private static byte[]? CopySequenceToBuffer(byte[]? sequence, byte[] buffer, int offset, int count, ref int read)
    {
        var bytesToRead = Math.Min(sequence!.Length, count - read);
        Buffer.BlockCopy(sequence, 0, buffer, offset + read, bytesToRead);
        read += bytesToRead;
        byte[]? remainingBytes = null;
        if (bytesToRead < sequence.Length)
        {
            var remainingBytesCount = sequence.Length - bytesToRead;
            remainingBytes = new byte[remainingBytesCount];
            Buffer.BlockCopy(sequence, bytesToRead, remainingBytes, 0, remainingBytesCount);
        }

        return remainingBytes;
    }

    /// <summary>Stores the bytes for a data code or identifies a GIF control code.</summary>
    /// <param name="Bytes">The decoded bytes, or null for a clear or stop marker. The array is not copied.</param>
    /// <param name="IsClearCode">True for the code that resets the table.</param>
    /// <param name="IsStopCode">True for the code that ends the compressed data.</param>
    internal readonly record struct Sequence(byte[]? Bytes, bool IsClearCode, bool IsStopCode)
    {
        /// <summary>Gets the entry that resets the decoder's code table.</summary>
        internal static Sequence ClearCode => new(null, true, false);

        /// <summary>Gets the entry that marks the end of compressed data.</summary>
        internal static Sequence StopCode => new(null, false, true);

        /// <summary>Extends a data sequence without changing its current byte array.</summary>
        /// <param name="b">The byte to place after the existing bytes.</param>
        /// <returns>A new sequence containing the copied bytes and the appended byte.</returns>
        internal Sequence Append(byte b)
        {
            var bytes = new byte[Bytes!.Length + 1];
            Bytes.CopyTo(bytes, 0);
            bytes[Bytes.Length] = b;
            return new(bytes, false, false);
        }
    }
}
