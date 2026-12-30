// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks behaviour that was once wrong: settings that did nothing, empty data, and sizes that were cut short.</summary>
internal static class ReportedFaultCases
{
    /// <summary>The most entries, bins and dates tried.</summary>
    internal const int Maximum = 12;

    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 300;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>The number of tenths in one.</summary>
    internal const double Tenths = 10;

    /// <summary>A quarter turn in degrees.</summary>
    internal const int QuarterTurn = 90;

    /// <summary>The largest turn in degrees.</summary>
    internal const int FullTurn = 360;

    /// <summary>The position of a label.</summary>
    internal const int LabelPosition = 150;

    /// <summary>The alpha bits of a solid color.</summary>
    internal const uint Opaque = 0xFF000000;

    /// <summary>Checks a list holds the wanted number of zeroes.</summary>
    /// <param name="values">The list.</param>
    /// <param name="count">The number.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Zeroes(double[] values, int count) => values.Length == count && Array.TrueForAll(values, static value => Exactly.Same(value, 0));

    /// <summary>Draws a label and reports where it went.</summary>
    /// <param name="text">The text.</param>
    /// <param name="degrees">The turn.</param>
    /// <returns>The reported box.</returns>
    internal static PixelRect RenderedBox(string text, float degrees)
    {
        using SKBitmap bitmap = new(Size, Size);
        using SKCanvas canvas = new(bitmap);
        using var paint = Paint.NewDisposablePaint();
        LabelStyle style = new() { Text = text, Rotation = degrees };
        style.Render(canvas, new(LabelPosition, LabelPosition), paint);
        return style.LastRenderPixelRect;
    }
}
