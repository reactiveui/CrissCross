// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Packaging;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Opens image streams from files, application resources or cached web downloads.</summary>
internal static class UriLoader
{
    /// <summary>The completed download percentage.</summary>
    private const int CompletedDownloadPercentage = 100;

    /// <summary>The HTTP client shared by GIF downloads.</summary>
    private static readonly HttpClient HttpClient = new();

    /// <summary>The values that change after start up.</summary>
    private static UriLoaderState _state = new(Path.GetTempPath());

    /// <summary>Gets or sets the folder used to cache web downloads. The default is the system temporary folder.</summary>
    internal static string DownloadCacheLocation
    {
        get => _state.DownloadCacheLocation;
        set => _state = _state with { DownloadCacheLocation = value };
    }

    /// <summary>Opens an image stream and caches the download if it came from the web.</summary>
    /// <param name="uri">The absolute file, pack, HTTP or HTTPS URI.</param>
    /// <param name="progress">Receives download percentages, or -1 if the size is unknown. May be null.</param>
    /// <param name="limits">The limits on the download and the download cache.</param>
    /// <returns>A task that yields the open stream. The caller must dispose it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<Stream> GetStreamFromUriAsync(Uri uri, IProgress<int>? progress, ControlResourceLimits limits) =>
        GetStreamFromUriAsync(uri, progress, limits, OpenTempFileStreamAsync);

    /// <summary>Opens an image stream, with a given way to open a cached download.</summary>
    /// <param name="uri">The absolute file, pack, HTTP or HTTPS URI.</param>
    /// <param name="progress">Receives download percentages, or -1 if the size is unknown. May be null.</param>
    /// <param name="limits">The limits on the download and the download cache.</param>
    /// <param name="openCached">Opens a file of the download cache by name, giving null when it is absent.</param>
    /// <returns>A task that yields the open stream. The caller must dispose it.</returns>
    internal static Task<Stream> GetStreamFromUriAsync(
        Uri uri,
        IProgress<int>? progress,
        ControlResourceLimits limits,
        Func<string, Task<Stream?>> openCached) =>
        uri.IsAbsoluteUri && (uri.Scheme == "http" || uri.Scheme == "https")
            ? GetNetworkStreamAsync(uri, progress, limits, openCached)
            : GetStreamFromUriCoreAsync(uri);

    /// <summary>Gets the stream of an application resource.</summary>
    /// <param name="resource">The resource, or null when the site of origin could not supply it.</param>
    /// <returns>The stream of the resource.</returns>
    /// <exception cref="FileNotFoundException">There is no resource.</exception>
    internal static Stream StreamOf(System.Windows.Resources.StreamResourceInfo? resource) =>
        resource?.Stream ?? throw new FileNotFoundException("Cannot find file with the specified URI");

    /// <summary>Puts a finished download in place under its cache name.</summary>
    /// <param name="source">The path of the file this load wrote.</param>
    /// <param name="target">The path the download is cached under.</param>
    /// <param name="maxBytes">The largest file the caller accepts.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void PublishCacheFile(string source, string target, long maxBytes) =>
        DownloadCache.Publish(source, target, maxBytes);

    /// <summary>Opens a cached image or downloads it before opening.</summary>
    /// <param name="uri">The absolute HTTP or HTTPS address.</param>
    /// <param name="progress">Receives download updates when supplied. A cache hit only reports 100.</param>
    /// <param name="limits">The limits on the download and the download cache.</param>
    /// <param name="openCached">Opens a file of the download cache by name, giving null when it is absent.</param>
    /// <returns>A task that yields the open cache stream.</returns>
    /// <exception cref="FileNotFoundException">The downloaded file was removed before it could be opened.</exception>
    private static async Task<Stream> GetNetworkStreamAsync(
        Uri uri,
        IProgress<int>? progress,
        ControlResourceLimits limits,
        Func<string, Task<Stream?>> openCached)
    {
        var cacheFileName = DownloadCache.GetFileName(uri);
        var maxBytes = limits.MaximumDownloadBytes;
        var cacheStream = await openCached(cacheFileName);

        // A file cached under a larger limit is downloaded again, and refused if it is still too large.
        if (cacheStream is null || cacheStream.Length > maxBytes)
        {
            if (cacheStream is not null)
            {
                await cacheStream.DisposeAsync();
            }

            await DownloadToCacheFileAsync(uri, cacheFileName, maxBytes, progress);
            DownloadCache.Trim(_state.DownloadCacheLocation, limits.MaximumDownloadCacheBytes, cacheFileName);
            cacheStream = await openCached(cacheFileName)
                ?? throw new FileNotFoundException("The downloaded file was removed before it could be opened.", cacheFileName);
        }

        progress?.Report(CompletedDownloadPercentage);
        return cacheStream;
    }

    /// <summary>Downloads an image to its cache file and removes the file if the transfer fails.</summary>
    /// <param name="uri">The absolute HTTP or HTTPS address.</param>
    /// <param name="fileName">The file name within the download cache.</param>
    /// <param name="maxBytes">The most bytes to accept.</param>
    /// <param name="progress">Receives the percentage after each copied chunk, or -1 if the size is unknown. May be null.</param>
    /// <returns>A task that completes after the data is written and the file is closed.</returns>
    private static async Task DownloadToCacheFileAsync(Uri uri, string fileName, long maxBytes, IProgress<int>? progress)
    {
        // Each load writes its own file, so two loads of one address never write or read a half-written one.
        var part = $"{fileName}.{Guid.NewGuid():N}.part";
        try
        {
            var fileStream = await CreateTempFileStreamAsync(part);
            try
            {
                await DownloadCache.DownloadAsync(HttpClient, uri, fileStream, maxBytes, progress, CancellationToken.None);
            }
            finally
            {
                await fileStream.DisposeAsync();
            }

            PublishCacheFile(
                Path.Combine(_state.DownloadCacheLocation, part),
                Path.Combine(_state.DownloadCacheLocation, fileName),
                maxBytes);
        }
        finally
        {
            DeleteTempFile(part);
        }
    }

    /// <summary>Opens a local file, application resource or site-of-origin resource.</summary>
    /// <param name="uri">The absolute file or pack URI.</param>
    /// <returns>A task that yields the open stream. The caller must dispose it.</returns>
    /// <exception cref="FileNotFoundException">The requested file or resource does not exist.</exception>
    /// <exception cref="NotSupportedException">The URI uses a scheme other than file or pack.</exception>
    private static Task<Stream> GetStreamFromUriCoreAsync(Uri uri)
    {
        if (uri.Scheme == PackUriHelper.UriSchemePack)
        {
            return Task.FromResult(StreamOf(
                uri.Authority == "siteoforigin:,,,"
                    ? Application.GetRemoteStream(uri)
                    : Application.GetResourceStream(uri)));
        }

        if (uri.Scheme == Uri.UriSchemeFile)
        {
            return Task.FromResult<Stream>(File.OpenRead(uri.LocalPath));
        }

        throw new NotSupportedException("Only pack:, file:, http: and https: URIs are supported");
    }

    /// <summary>Ensures the cache directory exists and opens a cached download for reading.</summary>
    /// <param name="fileName">The file name within the download cache.</param>
    /// <returns>A completed task containing a read-only stream, or null if the file does not exist.</returns>
    private static Task<Stream?> OpenTempFileStreamAsync(string fileName)
    {
        if (!Directory.Exists(_state.DownloadCacheLocation))
        {
            _ = Directory.CreateDirectory(_state.DownloadCacheLocation);
        }

        var path = Path.Combine(_state.DownloadCacheLocation, fileName);
        Stream? stream = default;
        try
        {
            // Another load may be renaming its download onto this name, which only a reader that shares deletion can open.
            stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        }
        catch (FileNotFoundException) { }

        return Task.FromResult(stream);
    }

    /// <summary>Opens a cache file for writing and clears any content in the file.</summary>
    /// <param name="fileName">The file name within the download cache.</param>
    /// <returns>A completed task containing the writable stream.</returns>
    private static Task<Stream> CreateTempFileStreamAsync(string fileName)
    {
        var path = Path.Combine(_state.DownloadCacheLocation, fileName);
        Stream stream = File.OpenWrite(path);
        stream.SetLength(0);
        return Task.FromResult(stream);
    }

    /// <summary>Removes the cache entry if it exists.</summary>
    /// <param name="fileName">The file name within the download cache.</param>
    private static void DeleteTempFile(string fileName)
    {
        var path = Path.Combine(_state.DownloadCacheLocation, fileName);
        if (!File.Exists(path))
        {
            return;
        }

        File.Delete(path);
    }
}
