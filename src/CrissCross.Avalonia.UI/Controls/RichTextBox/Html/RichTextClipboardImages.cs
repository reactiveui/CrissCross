// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Embeds bounded local images in HTML clipboard content.</summary>
internal static class RichTextClipboardImages
{
    /// <summary>Read buffer size used for local image files.</summary>
    private const int ReadBufferSize = 81_920;

    /// <summary>Embeds supported local image sources as data URIs. Images over the limits keep their path.</summary>
    /// <param name="html">The HTML clipboard fragment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The HTML with accessible local images embedded.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<string> EmbedLocalImagesAsync(string html, CancellationToken cancellationToken) =>
        EmbedLocalImagesAsync(html, ControlResourceLimits.Default, cancellationToken);

    /// <summary>Embeds supported local image sources within the limits.</summary>
    /// <param name="html">The HTML clipboard fragment.</param>
    /// <param name="limits">The limits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The HTML with accessible local images embedded.</returns>
    /// <exception cref="InvalidDataException">The elements are nested more deeply than the editor accepts.</exception>
    internal static async Task<string> EmbedLocalImagesAsync(string html, ControlResourceLimits limits, CancellationToken cancellationToken)
    {
        ArgumentExceptionHelper.ThrowIfNull(html);
        cancellationToken.ThrowIfCancellationRequested();
        if (!html.Contains("<img", StringComparison.OrdinalIgnoreCase))
        {
            return html;
        }

        HtmlNesting.Check(html, limits);
        var document = HtmlDocumentParser.Parse(html);
        var images = document.FindAll(new HtmlMatch("img", "src"));
        if (images.Count == 0)
        {
            return html;
        }

        var read = new Dictionary<string, EmbeddedImage>(StringComparer.Ordinal);
        var count = 0;
        long total = 0;
        foreach (var image in images)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (count >= limits.MaximumPastedImages)
            {
                break;
            }

            var embedded = await ReadOnceAsync(image.GetAttribute("src"), read, limits.MaximumImageBytes, cancellationToken).ConfigureAwait(false);
            if (embedded.DataUri is null || embedded.Bytes > limits.MaximumPastedImageBytes - total)
            {
                continue;
            }

            count++;
            total += embedded.Bytes;
            image.SetAttribute("src", embedded.DataUri);
        }

        return count > 0 ? document.DocumentElement!.OuterHtml : html;
    }

    /// <summary>Reads the local image that a source names, reading each path once.</summary>
    /// <param name="source">The image source.</param>
    /// <param name="read">The images already read.</param>
    /// <param name="maximumBytes">The largest image file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A data URI and the number of bytes it holds, or a null URI when the source is not an image that can be embedded.</returns>
    private static async Task<EmbeddedImage> ReadOnceAsync(
        string? source,
        Dictionary<string, EmbeddedImage> read,
        long maximumBytes,
        CancellationToken cancellationToken)
    {
        var path = LocalImagePath.Get(source);
        var mimeType = GetMimeType(path);
        if (mimeType is null || !Path.IsPathRooted(path))
        {
            return default;
        }

        if (read.TryGetValue(path, out var embedded))
        {
            return embedded;
        }

        embedded = await TryReadImageAsync(path, mimeType, maximumBytes, cancellationToken).ConfigureAwait(false);
        read[path] = embedded;
        return embedded;
    }

    /// <summary>Gets the supported MIME type from the local file extension.</summary>
    /// <param name="path">The image path.</param>
    /// <returns>The MIME type for a supported format.</returns>
    private static string? GetMimeType(string? path) => Path.GetExtension(path)?.ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".bmp" => "image/bmp",
        ".webp" => "image/webp",
        _ => null
    };

    /// <summary>Reads a local image when it is a regular file within the size limit.</summary>
    /// <param name="path">The image path.</param>
    /// <param name="mimeType">The supported MIME type.</param>
    /// <param name="maximumBytes">The largest image file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A data URI and the number of bytes it holds, or a null URI when the file cannot be embedded.</returns>
    private static async Task<EmbeddedImage> TryReadImageAsync(string path, string mimeType, long maximumBytes, CancellationToken cancellationToken)
    {
        try
        {
            if (!RichTextImageFiles.IsRegularFile(path))
            {
                return default;
            }

            byte[]? bytes;
            await using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, ReadBufferSize, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                bytes = await RichTextImageFiles.ReadAsync(stream, maximumBytes, cancellationToken).ConfigureAwait(false);
            }

            return bytes is null ? default : new($"data:{mimeType};base64,{Convert.ToBase64String(bytes)}", bytes.Length);
        }
        catch (Exception exception) when (RichTextImageFiles.IsReadFailure(exception))
        {
            return default;
        }
    }
}
