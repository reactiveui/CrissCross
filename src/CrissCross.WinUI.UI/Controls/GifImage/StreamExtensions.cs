// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Extensions;
#else
namespace CrissCross.WinUI.UI.Controls.Extensions;
#endif

/// <summary>Provides the stream operations that the shared GIF decoder uses.</summary>
internal static class StreamExtensions
{
    /// <summary>Adds exact reads and single byte reads to streams.</summary>
    /// <param name="stream">The stream to read or write.</param>
    extension(Stream stream)
    {
        /// <summary>Reads exactly the requested number of bytes, retrying partial reads.</summary>
        /// <param name="buffer">The array that receives the bytes.</param>
        /// <param name="offset">The zero-based starting index in the array.</param>
        /// <param name="count">The number of bytes to read.</param>
        /// <param name="cancellationToken">Cancels a pending read.</param>
        /// <returns>A task that completes when the requested range is filled.</returns>
        /// <exception cref="EndOfStreamException">The stream ends before the requested number of bytes is read.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal ValueTask ReadAllAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken = default) =>
            stream.ReadExactlyAsync(buffer.AsMemory(offset, count), cancellationToken);

        /// <summary>Reads one byte asynchronously.</summary>
        /// <param name="cancellationToken">Cancels a pending read.</param>
        /// <returns>A task that yields the byte from 0 to 255, or -1 at the end of the stream.</returns>
        internal async Task<int> ReadByteAsync(CancellationToken cancellationToken = default) =>
            await stream.ReadByteAsync(new byte[1], cancellationToken).ConfigureAwait(false);

        /// <summary>Reads one byte asynchronously into an array the caller keeps, so a run of reads needs no other.</summary>
        /// <param name="buffer">A non-empty array whose first element receives the byte.</param>
        /// <param name="cancellationToken">Cancels a pending read.</param>
        /// <returns>A task that yields the byte from 0 to 255, or -1 at the end of the stream.</returns>
        internal async ValueTask<int> ReadByteAsync(byte[] buffer, CancellationToken cancellationToken)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(0, 1), cancellationToken).ConfigureAwait(false);
            return read == 0 ? -1 : buffer[0];
        }

        /// <summary>Writes an array range to the current stream position.</summary>
        /// <param name="buffer">The source array containing the bytes to write.</param>
        /// <param name="offset">The zero-based index of the first byte to write.</param>
        /// <param name="count">The number of bytes to write.</param>
        /// <param name="cancellationToken">Cancels a pending write.</param>
        /// <returns>A task that completes when the range has been written.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal ValueTask WriteBufferAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken = default) =>
            stream.WriteAsync(buffer.AsMemory(offset, count), cancellationToken);
    }
}
