// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Provides extension operations for axis coordinate and pixel conversions.</summary>
public static class IAxesExtensions
{
    /// <summary>Provides span and path-conversion operations for an axis pair.</summary>
    /// <param name="axes">The axis pair used by these operations.</param>
    extension(IAxes axes)
    {
        /// <summary>Sets the horizontal axis range to the specified span around its current center.</summary>
        /// <param name="span">The desired horizontal axis span.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void SetSpanX(double span) => axes.XAxis.Range = CoordinateRange.Around(axes.XAxis.Range.Center, span);

        /// <summary>Sets the vertical axis range to the specified span around its current center.</summary>
        /// <param name="span">The desired vertical axis span.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void SetSpanY(double span) => axes.YAxis.Range = CoordinateRange.Around(axes.YAxis.Range.Center, span);

        /// <summary>Converts a coordinate path to a pixel path.</summary>
        /// <param name="path">The coordinate path to convert.</param>
        /// <returns>The converted pixel path.</returns>
        public PixelPath GetPixelPath(CoordinatePath path)
        {
            var pixels = new Pixel[path.Points.Count];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = axes.GetPixel(path.Points[i]);
            }

            return new(pixels, path.Close);
        }

        /// <summary>Converts coordinate paths to pixel paths.</summary>
        /// <param name="paths">The coordinate paths to convert.</param>
        /// <returns>The converted pixel paths.</returns>
        public PixelPath[] GetPixelPaths(CoordinatePath[] paths)
        {
            var pixelPaths = new PixelPath[paths.Length];
            for (int i = 0; i < paths.Length; i++)
            {
                pixelPaths[i] = axes.GetPixelPath(paths[i]);
            }

            return pixelPaths;
        }
    }
}
