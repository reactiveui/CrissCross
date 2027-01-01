// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using Avalonia.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Keeps what your loader returned for each remote address a document shows, so that rebuilding its text does not ask again.
/// The images stay yours: nothing here disposes them.
/// </summary>
[System.Diagnostics.DebuggerDisplay("RemoteImageCache: {_images.Count}")]
internal sealed class RemoteImageCache
{
    /// <summary>The answer for each address, including that there is no image.</summary>
    private readonly Dictionary<string, IImage?> _images = [with(StringComparer.Ordinal)];

    /// <summary>The loader which gave the answers held.</summary>
    private Func<Uri, IImage?>? _loader;

    /// <summary>Gets the image at an address, asking the loader only the first time.</summary>
    /// <param name="source">The address as the document writes it.</param>
    /// <param name="address">The address parsed.</param>
    /// <param name="loader">Your loader.</param>
    /// <param name="maximumPixels">The most pixels an image may have.</param>
    /// <returns>The image, or <see langword="null"/> when there is none or it is too large.</returns>
    internal IImage? Get(string source, Uri address, Func<Uri, IImage?> loader, long maximumPixels)
    {
        if (_loader != loader)
        {
            _images.Clear();
            _loader = loader;
        }

        ref var image = ref System.Runtime.InteropServices.CollectionsMarshal.GetValueRefOrAddDefault(_images, source, out var isHeld);
        if (!isHeld)
        {
            image = Ask(address, loader);
        }

        return image is Bitmap bitmap && (long)bitmap.PixelSize.Width * bitmap.PixelSize.Height > maximumPixels ? null : image;
    }

    /// <summary>Forgets the addresses a document no longer shows.</summary>
    /// <param name="segments">The text the document now holds.</param>
    internal void KeepOnly(IReadOnlyList<TextSegment>? segments)
    {
        if (_images.Count == 0)
        {
            return;
        }

        HashSet<string> shown = [with(StringComparer.Ordinal)];
        Collect(segments, shown);
        List<string> gone = [];
        foreach (var source in _images.Keys)
        {
            if (!shown.Contains(source))
            {
                gone.Add(source);
            }
        }

        foreach (var source in gone)
        {
            _ = _images.Remove(source);
        }
    }

    /// <summary>Adds the image addresses of some text, including the text in table cells.</summary>
    /// <param name="segments">The text.</param>
    /// <param name="shown">The addresses found.</param>
    private static void Collect(IReadOnlyList<TextSegment>? segments, HashSet<string> shown)
    {
        for (var index = 0; index < (segments?.Count ?? 0); index++)
        {
            var segment = segments![index];
            if (segment is { IsImage: true, ImageSource: { } source })
            {
                _ = shown.Add(source);
            }

            var cells = segment.Table?.Cells;
            for (var i = 0; i < (cells?.Count ?? 0); i++)
            {
                Collect(cells![i].Segments, shown);
            }
        }
    }

    /// <summary>Asks the loader, taking a failure to mean there is no image.</summary>
    /// <param name="address">The address.</param>
    /// <param name="loader">The loader.</param>
    /// <returns>The image, or nothing.</returns>
    private static IImage? Ask(Uri address, Func<Uri, IImage?> loader)
    {
        try
        {
            return loader(address);
        }
        catch
        {
            return null;
        }
    }
}
