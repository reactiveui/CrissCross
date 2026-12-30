// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that dragging, scrolling and zooming move the view the way the cursor suggests.</summary>
internal static class UserInputCases
{
    /// <summary>The largest error allowed, as a part of the visible range.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>The space around the plot, which holds the axes.</summary>
    internal const int Padding = 50;

    /// <summary>The start of the drawing area where the cursor moves, away from its edges.</summary>
    internal const int Near = 130;

    /// <summary>The end of the drawing area where the cursor moves.</summary>
    internal const int Far = 190;

    /// <summary>The largest value on an axis.</summary>
    internal const int MaximumValue = 100;

    /// <summary>The shortest move that counts as a drag.</summary>
    internal const int DragDistance = 5;

    /// <summary>The largest scale of a plot. Everything still fits the drawing at this size.</summary>
    internal const double LargeScale = 1.25;

    /// <summary>A scale that makes a plot smaller.</summary>
    internal const double SmallScale = 0.8;

    /// <summary>Makes a view, its scale, and two cursor positions inside the plot.</summary>
    internal static readonly Gen<View> Views =
        from left in Gen.Int[-MaximumValue, MaximumValue]
        from width in Gen.Int[1, MaximumValue]
        from bottom in Gen.Int[-MaximumValue, MaximumValue]
        from height in Gen.Int[1, MaximumValue]
        from reverseX in Gen.Bool
        from reverseY in Gen.Bool
        from scale in Gen.OneOf(1, SmallScale, LargeScale)
        from start in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far], Drawn.Of)
        from end in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far], Drawn.Of)
        select new View(
            reverseX ? new(left + width, left) : new(left, left + width),
            reverseY ? new(bottom + height, bottom) : new(bottom, bottom + height),
            scale,
            new(start.First, start.Second),
            new(end.First, end.Second));

    /// <summary>Compares two values, allowing for rounding.</summary>
    /// <param name="actual">The value found.</param>
    /// <param name="expected">The value wanted.</param>
    /// <param name="span">The visible range.</param>
    /// <returns>Whether they are close.</returns>
    internal static bool IsClose(double actual, double expected, double span) => Math.Abs(actual - expected) <= Math.Abs(span) * Tolerance;

    /// <summary>What a plot shows, and where the cursor goes.</summary>
    /// <param name="X">The horizontal range, which may be reversed.</param>
    /// <param name="Y">The vertical range, which may be reversed.</param>
    /// <param name="Scale">The scale of the plot.</param>
    /// <param name="From">The first cursor position.</param>
    /// <param name="To">The second cursor position.</param>
    internal sealed record View(CoordinateRange X, CoordinateRange Y, double Scale, Pixel From, Pixel To)
    {
        /// <summary>Gets a value indicating whether the cursor moves far enough along both axes to count as a drag.</summary>
        internal bool IsDrag => Math.Abs(From.X - To.X) >= DragDistance && Math.Abs(From.Y - To.Y) >= DragDistance;

        /// <summary>Opens a control that shows this view, with a layout that does not depend on its labels.</summary>
        /// <returns>The control.</returns>
        internal MockPlotControl Open()
        {
            var control = MockPlotControl.Create();
            control.Plot.ScaleFactor = Scale;
            control.Plot.Layout.Fixed(new PixelPadding(Padding));
            _ = control.Plot.Add.Marker(0, 0);
            control.Plot.Axes.SetLimits(X.Value1, X.Value2, Y.Value1, Y.Value2);
            control.Refresh();
            return control;
        }

        /// <summary>Checks two locations are at almost the same place in this view.</summary>
        /// <param name="actual">The location found.</param>
        /// <param name="expected">The location wanted.</param>
        /// <returns>Whether they are close.</returns>
        internal bool IsNear(Coordinates actual, Coordinates expected) => IsClose(actual.X, expected.X, X.Span) && IsClose(actual.Y, expected.Y, Y.Span);

        /// <summary>Checks a plot shows this view.</summary>
        /// <param name="plot">The plot.</param>
        /// <returns>Whether it does.</returns>
        internal bool IsShownBy(Plot plot) => ShowsX(plot, X.Value1, X.Value2) && ShowsY(plot, Y.Value1, Y.Value2);

        /// <summary>Checks the ends of the horizontal axis.</summary>
        /// <param name="plot">The plot.</param>
        /// <param name="left">The value at the left.</param>
        /// <param name="right">The value at the right.</param>
        /// <returns>Whether they match.</returns>
        internal bool ShowsX(Plot plot, double left, double right) => IsClose(plot.Axes.Bottom.Min, left, X.Span) && IsClose(plot.Axes.Bottom.Max, right, X.Span);

        /// <summary>Checks the ends of the vertical axis.</summary>
        /// <param name="plot">The plot.</param>
        /// <param name="bottom">The value at the bottom.</param>
        /// <param name="top">The value at the top.</param>
        /// <returns>Whether they match.</returns>
        internal bool ShowsY(Plot plot, double bottom, double top) => IsClose(plot.Axes.Left.Min, bottom, Y.Span) && IsClose(plot.Axes.Left.Max, top, Y.Span);
    }
}
