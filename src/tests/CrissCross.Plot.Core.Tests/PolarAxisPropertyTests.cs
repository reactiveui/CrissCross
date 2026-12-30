// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.AxisRules;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using Checker = CrissCross.Plot.Hatches.Checker;
using PolarAxis = CrissCross.Plot.Plottables.PolarAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks polar axes put points, circles and spokes where their angles say.</summary>
public sealed partial class PolarAxisPropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 300;

    /// <summary>The number of degrees in a turn.</summary>
    private const double FullTurn = 360;

    /// <summary>The number of degrees in half of a turn.</summary>
    private const double HalfTurn = 180;

    /// <summary>The number of degrees in a quarter of a turn.</summary>
    private const double QuarterTurn = 90;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Checks points match plain trigonometry, with any rotation and direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Points_FollowRotationAndDirection() =>
        await Assert.That(static () => Gen.Select(Gen.Double[0, 10], Gen.Double[-720, 720], Gen.Double[-720, 720], Gen.Bool, Drawn.Of).Sample(static input =>
        {
            var (radius, degrees, rotation, isClockwise) = input;
            var axis = new PolarAxis { Rotation = Angle.FromDegrees(rotation), Clockwise = isClockwise };
            var radians = (isClockwise ? -1 : 1) * (degrees + rotation) * Math.PI / HalfTurn;
            var point = axis.GetCoordinates(radius, degrees);
            return Math.Abs(point.X - (radius * Math.Cos(radians))) < Tolerance && Math.Abs(point.Y - (radius * Math.Sin(radians))) < Tolerance;
        })).ThrowsNothing();

    /// <summary>Checks a part of a circle is drawn at its own angles, turned with the axis.</summary>
    /// <param name="start">The start of the part, in degrees.</param>
    /// <param name="rotation">The rotation of the axis, in degrees.</param>
    /// <param name="isClockwise">Whether angles run clockwise.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Arcs_FollowRotationAndDirection([Matrix(0, 90, 200)] int start, [Matrix(0, 45)] int rotation, [Matrix(true, false)] bool isClockwise)
    {
        const double Reach = 2;
        const float LineWidth = 5;
        using var plot = new Plot();
        var axis = plot.Add.PolarAxis();
        axis.SetCircles([1]);
        axis.Spokes.Clear();
        axis.Rotation = Angle.FromDegrees(rotation);
        axis.Clockwise = isClockwise;
        var circle = axis.Circles[0];
        circle.LineColor = Colors.Red;
        circle.LineWidth = LineWidth;
        circle.LinePattern = LinePattern.Solid;
        circle.StartAngle = Angle.FromDegrees(start);
        circle.SweepAngle = Angle.FromDegrees(QuarterTurn);
        plot.Axes.SetLimits(-Reach, Reach, -Reach, Reach);
        using var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, Size, Size);
        canvas.Flush();

        for (var quarter = 0; quarter < FullTurn / QuarterTurn; quarter++)
        {
            var pixel = plot.GetPixel(axis.GetCoordinates(1, start + (QuarterTurn * (quarter + (1 / Reach)))));
            await Assert.That(picture.GetPixel((int)pixel.X, (int)pixel.Y) == SKColors.Red).IsEqualTo(quarter is 0);
        }
    }

    /// <summary>Checks circles and spokes are evenly spaced and labeled, and set the limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task CirclesAndSpokes_AreEvenlySpaced() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, 12], Gen.Double[0.1, 100], Drawn.Of).Sample(static input =>
        {
            var (count, radius) = input;
            var axis = new PolarAxis();
            axis.SetCircles(radius, count);
            axis.SetSpokes(count, radius);
            for (var i = 0; i < count; i++)
            {
                var expected = i * FullTurn / count;
                if (Math.Abs(axis.Circles[i].Radius - (radius * (i + 1) / count)) > Tolerance || Math.Abs(axis.Spokes[i].Angle.Degrees - expected) > Tolerance)
                {
                    return false;
                }
            }

            axis.SetSpokes(new string[count], radius);
            var limits = axis.GetAxisLimits();
            var furthest = Math.Max(radius, axis.Spokes[0].LabelLength);
            return axis.Spokes.Count == count && limits == new AxisLimits(-furthest, furthest, -furthest, furthest);
        })).ThrowsNothing();

    /// <summary>Checks values are placed on the spokes in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_AreOnTheirSpokes()
    {
        const double Far = 2;
        var axis = new PolarAxis();
        axis.SetSpokes(["east", "north", "west", "south"], 1);
        var points = axis.GetCoordinates([1, Far, 1, Far]);

        await Assert.That(Math.Abs(points[1].Y - Far)).IsLessThan(Tolerance);
        await Assert.That(Math.Abs(points[^1].Y + Far)).IsLessThan(Tolerance);
        await Assert.That(() => axis.GetCoordinates([1])).Throws<ArgumentException>();
        await Assert.That(() => axis.SetCircles([1], [])).Throws<ArgumentException>();
        await Assert.That(() => axis.SetSpokes([Angle.FromDegrees(0)], 1, [])).Throws<ArgumentException>();
        await Assert.That(new PolarAxis().GetAxisLimits()).IsEqualTo(AxisLimits.NoLimits);
    }

    /// <summary>Checks the disc is filled on normal and reversed axes, with round and straight lines.</summary>
    /// <param name="isReversed">Whether the horizontal axis is reversed.</param>
    /// <param name="isStraight">Whether lines run straight between the spokes.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Disc_IsFilled([Matrix(true, false)] bool isReversed, [Matrix(true, false)] bool isStraight)
    {
        const double Inside = 0.55;
        const double Reach = 2;
        using var plot = new Plot();
        var axis = plot.Add.PolarAxis(1, 1);
        axis.FillColor = Colors.Red;
        axis.StraightLines = isStraight;
        axis.SetCircles([1]);
        plot.Axes.SetLimits(isReversed ? Reach : -Reach, isReversed ? -Reach : Reach, -Reach, Reach);
        using var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        var inside = plot.GetPixel(axis.GetCoordinates(Inside, QuarterTurn / Reach));
        var outside = plot.GetPixel(new(1, 1));

        await Assert.That(picture.GetPixel((int)inside.X, (int)inside.Y)).IsEqualTo(SKColors.Red);
        await Assert.That(picture.GetPixel((int)outside.X, (int)outside.Y)).IsNotEqualTo(SKColors.Red);
    }

    /// <summary>Checks the square rule is added once, and only when none is there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareRule_IsAddedOnce()
    {
        using var plot = new Plot();
        _ = plot.Add.PolarAxis();
        plot.DrawLayout();
        plot.DrawLayout();

        await Assert.That(plot.Axes.Rules.Count).IsEqualTo(1);
    }

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new PolarAxis(),
                SettingCheck.Of<PolarAxis, Color>(
                    nameof(PolarAxis.FillHatchColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillHatchColor = value,
                    static owner => owner.FillHatchColor),
                SettingCheck.Of<PolarAxis, IHatch?>(
                    nameof(PolarAxis.FillHatch),
                    Gen.Const(static () => (IHatch)new Checker()).Null(),
                    static (owner, value) => owner.FillHatch = value,
                    static owner => owner.FillHatch)) > 0).IsTrue();

    /// <summary>Checks a drawn polar axis keeps the plot square, adding the rule only once, and its fill and shape are drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rendering_KeepsThePlotSquare()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[3, PolarAxisCases.Maximum], Gen.Bool, Gen.UInt, Drawn.Of), static input =>
        {
            var (count, straight, argb) = input;
            using var plot = new Plot();
            var axis = plot.Add.PolarAxis(count);
            axis.SetCircles(count, count);
            axis.StraightLines = straight;
            axis.FillColor = Color.FromARGB(argb);
            _ = plot.GetImage(PolarAxisCases.Size, PolarAxisCases.Size);
            axis.UpdateAxisLimits(plot);
            var rules = plot.Axes.Rules.FindAll(static rule => rule is SquareZoomOut).Count;
            LegendItem[] listed = [.. axis.LegendItems];
            return rules == 1 && listed.Length == 0 && axis.ManageAxisLimits && axis.FillStyle.Color == axis.FillColor;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
