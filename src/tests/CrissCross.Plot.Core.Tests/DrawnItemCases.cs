// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the pictures of every kind of item: where its marks are, their color and width, hiding, order and clipping.</summary>
public static class DrawnItemCases
{
    /// <summary>The units an item is moved by.</summary>
    internal const int Step = 3;

    /// <summary>The units that put an item across the edge of the view.</summary>
    internal const int OverTheEdge = 9;

    /// <summary>The pixels a mark may reach past the data it stands for.</summary>
    internal const int Slack = 12;

    /// <summary>The pixels a box may be out by after a move, from smoothing and caps.</summary>
    internal const int Rounding = 2;

    /// <summary>Divides in two.</summary>
    internal const int Halved = 2;

    /// <summary>A thick line.</summary>
    internal const float Thick = 7;

    /// <summary>A thin line.</summary>
    internal const float Thin = 2;

    /// <summary>The color items are drawn in, which nothing else on a plot uses.</summary>
    internal static readonly Color Ink = new(255, 0, 255);

    /// <summary>A second color, to tell two items apart.</summary>
    internal static readonly Color Other = new(0, 255, 255);

    /// <summary>Gets the names of the items.</summary>
    /// <returns>The names.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> Names() => DrawnItems.Names();

    /// <summary>Gets the pixels a rectangle of data covers.</summary>
    /// <param name="bounds">The rectangle.</param>
    /// <param name="x">The units moved across.</param>
    /// <param name="y">The units moved up.</param>
    /// <returns>Its edges in pixels.</returns>
    internal static Drawn<int, int, int, int> Area(in CoordinateRect bounds, int x, int y) =>
        new(Across(bounds.Left + x), Across(bounds.Right + x), Down(bounds.Top + y), Down(bounds.Bottom + y));

    /// <summary>Gets the pixel a horizontal position falls on.</summary>
    /// <param name="value">The position.</param>
    /// <returns>The pixel.</returns>
    internal static int Across(double value) => Picture.Margin + (int)((value + Picture.Reach) * Picture.Unit);

    /// <summary>Gets the pixel a vertical position falls on.</summary>
    /// <param name="value">The position.</param>
    /// <returns>The pixel.</returns>
    internal static int Down(double value) => Picture.Margin + (int)((Picture.Reach - value) * Picture.Unit);
}
