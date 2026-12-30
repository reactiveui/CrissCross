// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Decodes still pictures that come from outside the app.</summary>
internal static class StillImage
{
    /// <summary>Decodes a picture after checking the size its header claims.</summary>
    /// <param name="stream">The encoded picture. It must support seeking.</param>
    /// <param name="maxPixels">The most pixels to decode.</param>
    /// <returns>The frozen picture.</returns>
    /// <exception cref="InvalidDataException">The picture has too many pixels.</exception>
    internal static BitmapImage Decode(Stream stream, long maxPixels)
    {
        _ = stream.Seek(0, SeekOrigin.Begin);
        var header = BitmapDecoder.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None).Frames[0];
        GifLimits.EnsurePixels(header.PixelWidth, header.PixelHeight, maxPixels);

        _ = stream.Seek(0, SeekOrigin.Begin);
        BitmapImage bitmap = new();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = stream;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }
}
