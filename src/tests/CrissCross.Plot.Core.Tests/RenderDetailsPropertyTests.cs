// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the scale a render reports for each axis.</summary>
public sealed partial class RenderDetailsPropertyTests
{
    /// <summary>The width and height of the render.</summary>
    private const int Size = 400;

    /// <summary>Checks an axis of the plot has its own scale, and any other axis gets the main one and false.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scales_ArePixelsOverUnits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, 1_000], Gen.Int[1, 1_000], Drawn.Of), static input =>
        {
            var (across, up) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(0, across, 0, up);
            plot.RenderInMemory(Size, Size);
            var details = plot.LastRender;
            var width = details.DataRect.Width;
            var height = details.DataRect.Height;

            var foundPxX = details.TryGetPixelPerUnitX(plot.Axes.Bottom, out var pxX);
            var foundPxY = details.TryGetPixelPerUnitY(plot.Axes.Left, out var pxY);
            var foundUnitX = details.TryGetUnitPerPixelX(plot.Axes.Bottom, out var unitX);
            var foundUnitY = details.TryGetUnitPerPixelY(plot.Axes.Left, out var unitY);
            var otherFoundPxX = details.TryGetPixelPerUnitX(new BottomAxis(), out var otherPxX);
            var otherFoundPxY = details.TryGetPixelPerUnitY(null, out var otherPxY);
            var otherFoundUnitX = details.TryGetUnitPerPixelX(null, out var otherUnitX);
            var otherFoundUnitY = details.TryGetUnitPerPixelY(new LeftAxis(), out var otherUnitY);

            return foundPxX && foundPxY && foundUnitX && foundUnitY
                && !otherFoundPxX && !otherFoundPxY && !otherFoundUnitX && !otherFoundUnitY
                && Exactly.Same(pxX, width / (double)across) && Exactly.Same(pxY, height / (double)up)
                && Exactly.Same(unitX, across / (double)width) && Exactly.Same(unitY, up / (double)height)
                && Exactly.Same(details.UnitsPerPxX, unitX) && Exactly.Same(details.UnitsPerPxY, unitY)
                && Exactly.Same(otherPxX, pxX) && Exactly.Same(otherPxY, pxY)
                && Exactly.Same(otherUnitX, unitX) && Exactly.Same(otherUnitY, unitY);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the two scales of a drawn axis are each other's inverse.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scales_AreEachOthersInverse()
    {
        const int Largest = 1_000;
        const double Tolerance = 1e-9;
        var lengths = Gen.Int[1, Largest];
        var checks = PropertyCheck.Holds(Gen.Select(lengths, lengths, Drawn.Of), static input =>
        {
            var (span, pixels) = input;
            CoordinateRange range = new(0, span);

            var hasPixels = RenderDetails.TryPixelsPerUnit(range, pixels, 0, out var pixelsPerUnit);
            var hasUnits = RenderDetails.TryUnitsPerPixel(range, pixels, 0, out var unitsPerPixel);

            return hasPixels && hasUnits && Math.Abs((pixelsPerUnit * unitsPerPixel) - 1) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks what a drawing reports about itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderDetails_DescribeTheDrawing()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(
            Gen.Int[SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side * SharedUtilityMemberCases.Most],
            Gen.Int[SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side * SharedUtilityMemberCases.Most],
            Drawn.Of),
            static input =>
        {
            var (width, height) = input;
            using var plot = new Plot();
            using var first = plot.GetImage(width, height);
            using var second = plot.GetImage(width, height);
            var details = plot.RenderManager.LastRender;
            using SKBitmap bitmap = new(width, height);
            using SKCanvas canvas = new(bitmap);
            using RenderPack pack = new(plot, new(0, width, height, 0), canvas);
            pack.CalculateLayout();
            var made = new RenderDetails(pack, [new("step", TimeSpan.Zero)], details);
            return Math.Abs(details.FigureRect.Width - width) < SharedUtilityMemberCases.Tolerance && details.Padding.Left >= 0 && details.Elapsed >= TimeSpan.Zero
                && details.Timestamp != default && details.TimedActions.Count == plot.RenderManager.RenderActions.Count && details.Count == plot.RenderManager.RenderCount
                && !details.AxisLimitsChanged && !details.SizeChanged && details.AxisLimits.Equals(details.PreviousAxisLimits)
                && details.AxisLimitsByAxis.Count == details.PreviousAxisLimitsByAxis.Count
                && made.TimedActions.Count == 1 && made.Count == details.Count + 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the pixel and unit sizes of the last drawing agree with each other, with and without an axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderDetails_SizesAreReciprocal()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, SmallCases.Maximum], Gen.Int[1, SmallCases.Maximum], Drawn.Of), static input =>
        {
            var (width, height) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(0, width, 0, height);
            _ = plot.GetImage(SmallCases.Size, SmallCases.Size);
            var details = plot.LastRender;
            var found = details.TryGetUnitPerPixelX(plot.Axes.Bottom, out var unitX) && details.TryGetUnitPerPixelY(plot.Axes.Left, out var unitY)
                && details.TryGetPixelPerUnitX(plot.Axes.Bottom, out var pixelX) && details.TryGetPixelPerUnitY(plot.Axes.Left, out var pixelY)
                && Math.Abs((unitX * pixelX) - 1) < SmallCases.Tolerance && Math.Abs((unitY * pixelY) - 1) < SmallCases.Tolerance;
            var missingX = !details.TryGetUnitPerPixelX(null, out var fallbackX) && !details.TryGetPixelPerUnitX(null, out _);
            var missingY = !details.TryGetUnitPerPixelY(null, out var fallbackY) && !details.TryGetPixelPerUnitY(null, out _);
            return found && missingX && missingY && Math.Abs(fallbackX - details.UnitsPerPxX) < SmallCases.Tolerance
                && Math.Abs(fallbackY - details.UnitsPerPxY) < SmallCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the nearest point, by distance or by position across, is that found by measuring every point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearest_IsTheClosestPoint()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SortedSignalCases.Samples, Gen.Bool, static (data, rotated) => new TurnCase(data, rotated)), static input =>
        {
            var source = new SignalXYSourceDoubleArray(input.Data.Xs, input.Data.Ys);
            source.XScale = input.Data.Scale;
            source.YScale = input.Data.Scale;
            source.XOffset = input.Data.Offset;
            source.YOffset = -input.Data.Offset;
            source.Rotated = input.Rotated;
            return SortedSignalCases.OnPlot(input.Data, input.Rotated, (plot, pack, axes) =>
                SortedSignalCases.NearestIs(input.Data, plot.LastRender, input.Rotated, false, source.GetNearest)
                && SortedSignalCases.NearestIs(input.Data, plot.LastRender, input.Rotated, true, source.GetNearestX));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Points and which way up they are drawn.</summary>
    /// <param name="Data">The points.</param>
    /// <param name="Rotated">Whether positions run up the plot.</param>
    private readonly record struct TurnCase(SortedSignalCases.Sample Data, bool Rotated);
}
