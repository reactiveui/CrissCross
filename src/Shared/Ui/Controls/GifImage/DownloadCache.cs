// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Downloads web images within a size limit and keeps the folder of cached downloads bounded.</summary>
internal static partial class DownloadCache
{
    /// <summary>Downloads an address into a stream, refusing more than the limit whatever the server claims.</summary>
    /// <param name="client">The client.</param>
    /// <param name="uri">The HTTP or HTTPS address.</param>
    /// <param name="destination">Receives the body.</param>
    /// <param name="maxBytes">The most bytes to accept.</param>
    /// <param name="progress">Receives the percentage, or -1 when the size is unknown. May be null.</param>
    /// <param name="cancellationToken">Stops the download.</param>
    /// <returns>A task that completes when the body is written.</returns>
    /// <exception cref="InvalidDataException">The body is larger than the limit.</exception>
    /// <exception cref="HttpRequestException">The server refused the request.</exception>
    internal static async Task DownloadAsync(
        HttpClient client,
        Uri uri,
        Stream destination,
        long maxBytes,
        IProgress<int>? progress,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);

        // Only the headers are buffered; the body is read below, where it is counted.
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        _ = response.EnsureSuccessStatusCode();
        var length = response.Content.Headers.ContentLength ?? 0;
        if (length > maxBytes)
        {
            throw TooLarge(maxBytes);
        }

        var body = await StreamBuffers.OpenBodyAsync(response.Content, cancellationToken).ConfigureAwait(false);
        var buffer = new byte[ChunkSize];
        var total = 0L;
        int read;
        try
        {
            while ((read = await StreamBuffers.ReadAsync(body, buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false)) != 0)
            {
                total += read;
                if (total > maxBytes)
                {
                    throw TooLarge(maxBytes);
                }

                await StreamBuffers.WriteAsync(destination, buffer, 0, read, cancellationToken).ConfigureAwait(false);
                progress?.Report(length > 0 ? (int)Math.Min(Complete, Complete * total / length) : -1);
            }
        }
        finally
        {
            await body.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>Tells whether a failure is a file that is in use or may not be touched.</summary>
    /// <param name="exception">The failure.</param>
    /// <returns><see langword="true"/> for those two failures; every other one is a fault to report.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsFileAccessFailure(Exception exception) => exception is IOException or UnauthorizedAccessException;

    /// <summary>Deletes a file that may be in use.</summary>
    /// <param name="file">The file.</param>
    /// <returns>The bytes freed.</returns>
    private static long TryDelete(FileInfo file)
    {
        try
        {
            var length = file.Length;
            file.Delete();
            return length;
        }
        catch (Exception exception) when (IsFileAccessFailure(exception))
        {
            // Another animation or process is using it; it goes on a later trim.
            return 0;
        }
    }
}
