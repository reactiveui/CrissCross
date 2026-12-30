// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the render manager, automatic scaling, data makers, pictures, reports and the mock control.</summary>
internal static class SharedUtilityMemberCases
{
    /// <summary>The largest generated count.</summary>
    internal const int Most = 12;

    /// <summary>The side of a picture.</summary>
    internal const int Side = 40;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>A margin, as a part of the data.</summary>
    internal const double Margin = 0.25;

    /// <summary>One half.</summary>
    internal const double Half = 0.5;

    /// <summary>The level of the heading added to a report.</summary>
    internal const int HeadingLevel = 2;

    /// <summary>Draws a plot and reads the pixels strictly inside its data area.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The pixels.</returns>
    internal static List<SKColor> DataArea(Plot plot)
    {
        using var image = plot.GetImage(Side * Most, Side * Most);
        using var bitmap = SKBitmap.Decode(image.GetImageBytes());
        var area = plot.RenderManager.LastRender.DataRect;
        List<SKColor> pixels = [];
        for (var y = (int)area.Top + HeadingLevel; y < (int)area.Bottom - HeadingLevel; y++)
        {
            for (var x = (int)area.Left + HeadingLevel; x < (int)area.Right - HeadingLevel; x++)
            {
                pixels.Add(bitmap.GetPixel(x, y));
            }
        }

        return pixels;
    }

    /// <summary>Gets whether two sets of pixels are the same.</summary>
    /// <param name="first">The first set.</param>
    /// <param name="second">The second set.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Same(List<SKColor> first, List<SKColor> second)
    {
        var same = first.Count == second.Count;
        for (var index = 0; same && index < first.Count; index++)
        {
            same = first[index] == second[index];
        }

        return same;
    }

    /// <summary>Gets whether a major version is refused.</summary>
    /// <param name="major">The version.</param>
    /// <returns>Whether it was refused.</returns>
    internal static bool Refuses(int major)
    {
        try
        {
            Version.ShouldBe(major);
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    /// <summary>Gets whether text is in a page.</summary>
    /// <param name="page">The page.</param>
    /// <param name="text">The text.</param>
    /// <returns>Whether it is there.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Holds(string page, string text) => page.Contains(text, StringComparison.Ordinal);

    /// <summary>A tick chooser that offers its ticks whether or not they are in view.</summary>
    /// <param name="ticks">The ticks.</param>
    internal sealed class FixedTicks(Tick[] ticks) : ITickGenerator
    {
        /// <summary>Gets the ticks.</summary>
        public Tick[] Ticks { get; } = ticks;

        /// <summary>Gets or sets the most ticks.</summary>
        public int MaxTickCount { get; set; } = int.MaxValue;

        /// <summary>Keeps the ticks as they are.</summary>
        /// <param name="range">The view.</param>
        /// <param name="edge">The side.</param>
        /// <param name="size">The length of the axis.</param>
        /// <param name="paint">The paint.</param>
        /// <param name="labelStyle">The label style.</param>
        public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
        {
        }
    }
}
