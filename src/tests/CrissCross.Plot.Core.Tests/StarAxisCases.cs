// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the rings and spokes behind radial charts.</summary>
internal static class StarAxisCases
{
    /// <summary>The width and height of the picture.</summary>
    internal const int Size = 400;

    /// <summary>The number of spokes.</summary>
    internal const int SpokeCount = 4;

    /// <summary>The axis limit on each side.</summary>
    internal const double Limit = 1.25;

    /// <summary>Checks whether anything is drawn on or beside a pixel.</summary>
    /// <param name="picture">The picture.</param>
    /// <param name="pixel">The pixel.</param>
    /// <returns>Whether there is.</returns>
    internal static bool HasInk(SKBitmap picture, Pixel pixel)
    {
        for (var x = Math.Max(0, (int)pixel.X - 1); x <= Math.Min(Size - 1, (int)pixel.X + 1); x++)
        {
            if (picture.GetPixel(x, (int)pixel.Y) != SKColors.White)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Draws a star axis on its own.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="spokes">The number of spokes.</param>
    internal sealed class StarAxisItem(IStarAxis axis, int spokes) : IPlottable
    {
        /// <inheritdoc/>
        public bool IsVisible { get; set; } = true;

        /// <inheritdoc/>
        public IAxes Axes { get; set; } = new Axes();

        /// <inheritdoc/>
        public IEnumerable<LegendItem> LegendItems => LegendItem.None;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(RenderPack rp) => axis.Render(rp, Axes, 1, spokes, 0);
    }
}
