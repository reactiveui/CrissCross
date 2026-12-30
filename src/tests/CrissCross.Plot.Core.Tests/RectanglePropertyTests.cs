// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GeometryCases;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;
using Checker = CrissCross.Plot.Hatches.Checker;
using Rectangle = CrissCross.Plot.Plottables.Rectangle;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Rectangle"/>.</summary>
public sealed partial class RectanglePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Rectangle(),
                SettingCheck.Of<Rectangle, Color>(
                    nameof(Rectangle.FillHatchColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillHatchColor = value,
                    static owner => owner.FillHatchColor),
                SettingCheck.Of<Rectangle, IHatch?>(
                    nameof(Rectangle.FillHatch),
                    Gen.Const(static () => (IHatch)new Checker()).Null(),
                    static (owner, value) => owner.FillHatch = value,
                    static owner => owner.FillHatch)) > 0).IsTrue();

    /// <summary>Checks a coordinate rectangle grows to hold a point, holds what it held before, and stays reversed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandedRectangles_HoldThePointAndTheirCorners()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Fours, GeometryCases.Positions, GeometryCases.Positions, Drawn.Of), static input =>
        {
            var ((left, right, bottom, top), x, y) = input;
            CoordinateRect rect = new(left, right, bottom, top);
            Coordinates point = new(x, y);
            var expanded = rect.Expanded(point);
            return expanded.Contains(point)
                && expanded.Contains(rect.TopLeft) && expanded.Contains(rect.BottomRight)
                && (!rect.Contains(point) || expanded == rect)
                && (!rect.IsInvertedX || expanded.IsInvertedX)
                && (!rect.IsInvertedY || expanded.IsInvertedY);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a rectangle reaches its four edges, however they are ordered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rectangle_ReachesItsFourEdges()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(PlottableMeasureCases.Place, PlottableMeasureCases.Place, PlottableMeasureCases.Place, PlottableMeasureCases.Place, Gen.String, Drawn.Of),
            static input =>
        {
            var (x1, x2, y1, y2, name) = input;
            using var plot = Picture.Blank();
            var rectangle = plot.Add.Rectangle(0, 1, 0, 1);
            rectangle.X1 = x1;
            rectangle.X2 = x2;
            rectangle.Y1 = y1;
            rectangle.Y2 = y2;
            rectangle.FillColor = PlottableMeasureCases.Ink;
            rectangle.LineWidth = 0;
            rectangle.LegendText = name;
            _ = plot.HideLegend();

            var bounds = new AxisLimits(Math.Min(x1, x2), Math.Max(x1, x2), Math.Min(y1, y2), Math.Max(y1, y2));
            var legend = Listed(rectangle);
            var drawn = x1 == x2 || y1 == y2
                || PlottableMeasureCases.Covers(
                Picture.Of(plot).Find(PlottableMeasureCases.Ink),
                Math.Min(x1, x2),
                Math.Max(x1, x2),
                Math.Min(y1, y2),
                Math.Max(y1, y2),
                PlottableMeasureCases.Rounding);
            return rectangle.GetAxisLimits().Equals(bounds) && legend.Length == 1 && legend[0].LabelText == name && drawn;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a rectangle dragged with the middle button becomes the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MiddleDrag_ShowsTheRectangle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(UserInputCases.Views.Where(static view => view.IsDrag), static view =>
        {
            var control = view.Open();
            var plot = control.Plot;
            var first = plot.GetCoordinates(view.From);
            var second = plot.GetCoordinates(view.To);
            control.MiddleMouseDown(view.From);
            control.MoveMouse(view.To);
            var visible = plot.ZoomRectangle.IsVisible;
            control.MiddleMouseUp(view.To);
            var (left, right) = view.X.IsInverted ? Drawn.Of(Math.Max(first.X, second.X), Math.Min(first.X, second.X)) : Drawn.Of(Math.Min(first.X, second.X), Math.Max(first.X, second.X));
            var (bottom, top) = view.Y.IsInverted ? Drawn.Of(Math.Max(first.Y, second.Y), Math.Min(first.Y, second.Y)) : Drawn.Of(Math.Min(first.Y, second.Y), Math.Max(first.Y, second.Y));
            return visible
                && !plot.ZoomRectangle.IsVisible
                && view.ShowsX(plot, left, right)
                && view.ShowsY(plot, bottom, top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
