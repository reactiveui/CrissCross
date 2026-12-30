// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Reads and writes streams through arrays.</summary>
[ExcludeFromCodeCoverage]
internal static class StreamBuffers
{
    /// <summary>Opens the body of a response as a stream.</summary>
    /// <param name="content">The body.</param>
    /// <param name="cancellationToken">Cancels opening it, where the runtime can.</param>
    /// <returns>The stream.</returns>
    internal static Task<Stream> OpenBodyAsync(HttpContent content, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return content.ReadAsStreamAsync();
    }

    /// <summary>Makes one read into part of an array.</summary>
    /// <param name="stream">The stream to read.</param>
    /// <param name="buffer">The array that receives the bytes.</param>
    /// <param name="offset">The first index to fill.</param>
    /// <param name="count">The most bytes to read.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The number of bytes read, which can be fewer than asked for.</returns>
    internal static ValueTask<int> ReadAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
        new(stream.ReadAsync(buffer, offset, count, cancellationToken));

    /// <summary>Writes part of an array.</summary>
    /// <param name="stream">The stream to write.</param>
    /// <param name="buffer">The array that holds the bytes.</param>
    /// <param name="offset">The first index to write.</param>
    /// <param name="count">The number of bytes to write.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <returns>A task that completes when the bytes are written.</returns>
    internal static ValueTask WriteAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
        new(stream.WriteAsync(buffer, offset, count, cancellationToken));
}
#endif
