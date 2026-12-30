// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.AutoScalers;
using CrissCross.Plot.AxisLimitManagers;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.NearestPointCases;
using DataLogger = CrissCross.Plot.Plottables.DataLogger;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a data logger keeps what is added to it, draws it and keeps it in view.</summary>
public sealed partial class DataLoggerPropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 200;

    /// <summary>The far end of the axes.</summary>
    private const int Far = 10;

    /// <summary>Makes a range, which can be empty.</summary>
    private static readonly Gen<CoordinateRange> _ranges =
        Gen.Select(Gen.Int[-Far, Far], Gen.Int[0, Far], static (start, length) => new CoordinateRange(start, start + length));

    /// <summary>Checks a view that is close enough to the data stays still.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FullView_StaysStillWhileTheDataFits() =>
        await Assert.That(static () => Gen.Select(_ranges, Gen.Double.Unit, Gen.Double.Unit, Drawn.Of).Sample(static input =>
        {
            var (data, below, above) = input;
            var view = new CoordinateRange(data.Min - (data.Span * below), data.Max + (data.Span * above));
            var manager = new Full();
            return manager.GetRangeY(view, data) == view && manager.GetRangeX(view, data) == new CoordinateRange(data.Min, view.Max);
        })).ThrowsNothing();

    /// <summary>Checks values are given positions one period apart, after the last one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_ArePlacedByThePeriod()
    {
        const double Period = 0.5;
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Period = Period;
        logger.Add([1D, 1D]);
        logger.Add(1, 1);
        logger.Add(1D);
        logger.Add([Far], [1D]);
        logger.Add([new Coordinates(Far, Far)]);

        await Assert.That(logger.Data.Coordinates.ConvertAll(static point => point.X)).IsEquivalentTo([0, Period, 1, 1 + Period, Far, Far]);
        logger.Clear();
        await Assert.That(logger.Data.Coordinates).IsEmpty();
        await Assert.That(logger.HasNewData).IsTrue();
    }

    /// <summary>Checks invalid values are refused with a message that names them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidValues_AreRefused()
    {
        var logger = new DataLogger();
        logger.Add(1, 1);
        double[] none = [];

        await Assert.That(() => logger.Add(0, 1)).Throws<ArgumentException>();
        await Assert.That(() => logger.Add(null!, none)).Throws<ArgumentException>();
        await Assert.That(() => logger.Add(none, null!)).Throws<ArgumentException>();
        await Assert.That((await Assert.That(() => logger.Add(none, [1])).Throws<ArgumentException>())!.Message).Contains("ys");
        await Assert.That((await Assert.That(() => logger.Add((Coordinates[])null!)).Throws<ArgumentException>())!.Message).Contains("coordinates");
        await Assert.That(logger.Data.Coordinates.Count).IsEqualTo(1);
    }

    /// <summary>Checks each view holds the newest point as data arrives, turned and reversed.</summary>
    /// <param name="isRotated">Whether positions run up the vertical axis.</param>
    /// <param name="isReversed">Whether both axes are reversed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Views_HoldTheNewestPoint([Matrix(true, false)] bool isRotated, [Matrix(true, false)] bool isReversed)
    {
        foreach (var setView in new Action<DataLogger>[] { static logger => logger.ViewFull(), static logger => logger.ViewJump(Far), static logger => logger.ViewSlide(Far) })
        {
            using var plot = new Plot();
            var logger = plot.Add.DataLogger();
            logger.Rotated = isRotated;
            logger.InvertX = isReversed;
            logger.InvertY = isReversed;
            logger.Add(1D);
            setView(logger);
            for (var i = 0; i < Far * Far; i++)
            {
                logger.Add((double)i * i);
                plot.DrawLayout();
                var newest = logger.Data.Coordinates[^1];
                var limits = plot.Axes.GetLimits();
                await Assert.That(limits.Rect.XRange.Rectified().Contains(isRotated ? newest.Y : newest.X)).IsTrue();
                await Assert.That(limits.Rect.YRange.Rectified().Contains(isRotated ? newest.X : newest.Y)).IsTrue();
                await Assert.That(limits.Left > limits.Right).IsEqualTo(isReversed);
                await Assert.That(limits.Bottom > limits.Top).IsEqualTo(isReversed);
            }

            await Assert.That(logger.HasNewData).IsFalse();
        }
    }

    /// <summary>Checks a single point is in view and can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SinglePoint_IsInView()
    {
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Add(Far, Far);
        plot.DrawLayout();
        var pixel = plot.GetPixel(new(Far, Far));

        await Assert.That(plot.LastRender.DataRect.Contains(pixel)).IsTrue();
    }

    /// <summary>Checks steps turn at the corner that their style says.</summary>
    /// <param name="style">The way that points are joined.</param>
    /// <param name="x">The horizontal position of the corner.</param>
    /// <param name="y">The vertical position of the corner.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ConnectStyle.Straight, 5, 5)]
    [Arguments(ConnectStyle.StepHorizontal, 10, 0)]
    [Arguments(ConnectStyle.StepVertical, 0, 10)]
    public async Task Steps_TurnAtTheirCorner(ConnectStyle style, int x, int y)
    {
        const float Width = 6;
        const int Halfway = 5;
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Add([0D, Far], [0D, Far]);
        logger.ConnectStyle = style;
        logger.Color = Colors.Red;
        logger.LineWidth = Width;
        logger.ManageAxisLimits = false;
        plot.HideGrid();
        plot.Axes.SetLimits(-1, Far + 1, -1, Far + 1);
        using var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        foreach (var corner in new Coordinates[] { new(Halfway, Halfway), new(Far, 0), new(0, Far) })
        {
            var pixel = plot.GetPixel(corner);
            await Assert.That(picture.GetPixel((int)pixel.X, (int)pixel.Y) == SKColors.Red).IsEqualTo(corner == new Coordinates(x, y));
        }
    }

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new DataLogger(),
                SettingCheck.Of<DataLogger, Color>(
                    nameof(DataLogger.LineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.LineColor = value,
                    static owner => owner.LineColor),
                SettingCheck.Of<DataLogger, float>(
                    nameof(DataLogger.MarkerSize),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerSize = value,
                    static owner => owner.MarkerSize),
                SettingCheck.Of<DataLogger, Color>(
                    nameof(DataLogger.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<DataLogger, Color>(
                    nameof(DataLogger.MarkerLineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerLineColor = value,
                    static owner => owner.MarkerLineColor),
                SettingCheck.Of<DataLogger, float>(
                    nameof(DataLogger.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();

    /// <summary>Checks each way of adding values appends them, one period apart, and clearing empties the logger.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Adding_AppendsOnePeriodApart()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DataLoggerCases.SampleValues, DataLoggerCases.SampleValues, Gen.Int[1, DataLoggerCases.Maximum], Drawn.Of), static input =>
        {
            var (first, second, period) = input;
            DataLogger logger = new() { Period = period };
            foreach (var value in first)
            {
                logger.Add(value);
            }

            logger.Add(Array.ConvertAll(second, static value => (double)value).AsEnumerable());
            var count = first.Length + second.Length;
            var spaced = logger.Data.Coordinates.Count == count && logger.HasNewData;
            for (var index = 0; index < count; index++)
            {
                var value = index < first.Length ? first[index] : second[index - first.Length];
                spaced &= Exactly.Same(logger.Data.Coordinates[index].X, index * period)
                    && Exactly.Same(logger.Data.Coordinates[index].Y, value);
            }

            var last = (count - 1) * period;
            logger.Add(last + period, 0);
            logger.Add(new Coordinates(last + period + period, 0));
            var appended = logger.Data.Coordinates.Count == count + 1 + 1;
            logger.Clear();
            return spaced && appended && logger.Data.Coordinates.Count == 0
                && logger.GetNearestX(default, new(0, DataLoggerCases.Size, DataLoggerCases.Size, 0)).Equals(DataPoint.None);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a logger finds the point nearest the pointer, or none when all are too far.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logger_FindsTheNearestPoint()
    {
        var checks = PropertyCheck.Holds(NearestPointCases.Views, static view => Finds(
            view,
            static (logger, view, plot) => logger.GetNearest(view.Pointer, plot, view.Distance),
            alongOnly: false));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks everything with a color axis, managed limits or an automatic scale through its contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScalingContracts_FollowTheData()
    {
        var checks = PropertyCheck.Holds(Gen.Int[SharedRemainingContractCases.Half, SharedRemainingContractCases.Most], static size =>
        {
            using var plot = new Plot();
            var heatmap = plot.Add.Heatmap(new RectangularGrid<double>([[0, size], [1, 0]]));
            var ok = true;
            foreach (var source in new IHasColorAxis[] { heatmap })
            {
                var range = source.GetRange();
                ok &= source.Colormap is not null && range.Min <= 0 && range.Max >= size;
            }

            var streamer = plot.Add.DataStreamer(SharedRemainingContractCases.Most);
            var logger = plot.Add.DataLogger();
            for (var index = 0; index < size; index++)
            {
                streamer.Add(index);
                logger.Add(index);
            }

            foreach (var managed in new IManagesAxisLimits[] { streamer, logger })
            {
                managed.ManageAxisLimits = true;
                managed.UpdateAxisLimits(plot);
                ok &= managed.ManageAxisLimits && plot.Axes.GetLimits().Right > 0;
            }

            foreach (var scaler in new IAutoScaler[] { new FractionalAutoScaler() })
            {
                var limits = scaler.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left);
                scaler.AutoScaleAll(plot.PlottableList);
                ok &= limits.IsReal && plot.Axes.GetLimits().IsReal;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
