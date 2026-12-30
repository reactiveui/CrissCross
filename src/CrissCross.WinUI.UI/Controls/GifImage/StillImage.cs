// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Decodes a still picture that comes from outside the app, within a pixel limit.</summary>
internal static class StillImage
{
    /// <summary>Reads the size from the picture's header, then decodes it if it is within the limit.</summary>
    /// <param name="stream">The picture, in a stream that can seek.</param>
    /// <param name="maximumPixels">The most pixels to decode.</param>
    /// <returns>A task that yields the picture. Call it on the thread of the window that shows it.</returns>
    /// <exception cref="InvalidDataException">The picture has more pixels than the limit.</exception>
    internal static async Task<BitmapImage> DecodeAsync(Stream stream, long maximumPixels)
    {
        _ = stream.Seek(0, SeekOrigin.Begin);
        var source = stream.AsRandomAccessStream();
        var header = await BitmapDecoder.CreateAsync(source);
        GifLimits.EnsurePixels((int)header.PixelWidth, (int)header.PixelHeight, maximumPixels);

        source.Seek(0);
        BitmapImage bitmap = new();
        await bitmap.SetSourceAsync(source);
        return bitmap;
    }
}
