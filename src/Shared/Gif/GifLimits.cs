// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Checks a picture's claimed size before memory is allocated from it.</summary>
internal static class GifLimits
{
    /// <summary>Refuses an image or frame with more pixels than allowed.</summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="maxPixels">The most pixels allowed.</param>
    /// <exception cref="InvalidDataException">There are too many pixels.</exception>
    internal static void EnsurePixels(int width, int height, long maxPixels)
    {
        if ((long)width * height <= maxPixels)
        {
            return;
        }

        throw new InvalidDataException($"The image is {width} by {height} pixels, above the limit of {maxPixels} pixels.");
    }

    /// <summary>Gets whether every decoded frame, one byte per pixel, fits in the cache together.</summary>
    /// <typeparam name="T">The frame type.</typeparam>
    /// <param name="frames">The frames.</param>
    /// <param name="size">Gets the size of a frame.</param>
    /// <param name="maxBytes">The most bytes the cache may hold.</param>
    /// <returns>True when they all fit.</returns>
    internal static bool FitsCache<T>(IEnumerable<T> frames, Func<T, GifFrameSize> size, long maxBytes)
    {
        var total = 0L;
        foreach (var frame in frames)
        {
            var (width, height) = size(frame);
            var bytes = (long)width * height;

            // Subtracting keeps the sum from overflowing under the largest limit.
            if (bytes > maxBytes - total)
            {
                return false;
            }

            total += bytes;
        }

        return true;
    }
}
