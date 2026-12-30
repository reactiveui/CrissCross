// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.PathStrategies;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.DataSourceCases;
using static CrissCross.Plot.Core.Tests.NearestPointCases;
using static CrissCross.Plot.Core.Tests.OptionCases;
using static CrissCross.Plot.Core.Tests.ScatterSourceCases;
using static CrissCross.Plot.Core.Tests.SharedTailContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how scatter lines join their points, and what they fill.</summary>
public sealed partial class ScatterPropertyTests
{
    /// <summary>The largest value on an axis.</summary>
    private const int MaximumValue = 20;

    /// <summary>The largest scale and offset.</summary>
    private const int MaximumScale = 3;

    /// <summary>The most points in a line.</summary>
    private const int MaximumCount = 8;

    /// <summary>A tension between straight and fully curved.</summary>
    private const double Tension = 0.4;

    /// <summary>Makes values, some of which are missing.</summary>
    private static readonly Gen<double> _values = Weighted.Choose(
        Weighted.Of(1, Gen.Const(double.NaN)),
        Weighted.Of(MaximumCount, Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value)));

    /// <summary>Makes filled lines on normal and reversed axes.</summary>
    private static readonly Gen<Fill> _fills =
        from ys in _values.Array[2, MaximumCount]
        from baseline in Gen.Int[-MaximumValue - MaximumScale, MaximumValue + MaximumScale]
        from offset in Gen.Int[-MaximumScale, MaximumScale]
        from above in Gen.Bool
        from below in Gen.Bool
        from reversedX in Gen.Bool
        from reversedY in Gen.Bool
        from gradient in Gen.Enum<AxisGradientDirection>().Nullable()
        select new Fill(ys, baseline, offset, above, below, reversedX, reversedY, gradient);

    /// <summary>Checks a stepped line visits every point, and only moves straight across or straight up and down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Steps_TurnOnceBetweenPoints()
    {
        var points = Gen.Select(Gen.Int[0, MaximumValue], Gen.Int[0, MaximumValue], static (x, y) => new Pixel(x, y)).Array[1, MaximumCount];
        var checks = PropertyCheck.Holds(Gen.Select(points, Gen.Bool, Drawn.Of), static input =>
        {
            var (pixels, right) = input;
            var steps = Scatter.GetStepDisplayPixels(pixels, right);
            for (var index = 0; index < pixels.Length; index++)
            {
                if (steps[index + index] != pixels[index])
                {
                    return false;
                }

                if (index == 0)
                {
                    continue;
                }

                var before = pixels[index - 1];
                var after = pixels[index];
                if (steps[index + index - 1] != (right ? new Pixel(after.X, before.Y) : new Pixel(before.X, after.Y)))
                {
                    return false;
                }
            }

            return steps.Count == pixels.Length + pixels.Length - 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits just hold every point and the base of the fill, whatever the scale and offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_HoldThePointsAndTheFill()
    {
        var scales = Gen.OneOf(-MaximumScale, -1, 1, MaximumScale);
        var offsets = Gen.Int[-MaximumScale, MaximumScale];
        var points = Gen.Select(Gen.Int[-MaximumValue, MaximumValue], Gen.Int[-MaximumValue, MaximumValue], static (x, y) => new Coordinates(x, y)).Array[1, MaximumCount];
        var moves = Gen.Select(offsets, offsets, Drawn.Of);
        var inputs = Gen.Select(points, scales, scales, moves, Gen.Int[-MaximumValue, MaximumValue], Gen.Bool, Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (coordinates, scaleX, scaleY, (offsetX, offsetY), baseline, fills) = input;
            using var plot = new Plot();
            var scatter = plot.Add.Scatter(coordinates);
            scatter.ScaleX = scaleX;
            scatter.ScaleY = scaleY;
            scatter.OffsetX = offsetX;
            scatter.OffsetY = offsetY;
            scatter.FillY = fills;
            scatter.FillYValue = baseline;
            var (bottom, top) = fills ? Drawn.Of(baseline + (double)offsetY, baseline + (double)offsetY) : Drawn.Of(double.PositiveInfinity, double.NegativeInfinity);
            var left = double.PositiveInfinity;
            var right = double.NegativeInfinity;
            foreach (var point in coordinates)
            {
                var x = (point.X * scaleX) + offsetX;
                var y = (point.Y * scaleY) + offsetY;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
                bottom = Math.Min(bottom, y);
                top = Math.Max(top, y);
            }

            return scatter.GetAxisLimits() == new AxisLimits(left, right, bottom, top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares every pixel of a fill with the area between the line and its base, apart from those too near an edge to tell.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fill_LiesBetweenTheLineAndItsBase()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_fills, static fill => fill.IsDrawnRight());

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the short ways to set colors and curves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shortcuts_SetTheirParts()
    {
        using var plot = new Plot();
        var scatter = plot.Add.Scatter(1, 1);
        scatter.Color = Colors.Red;
        scatter.FillYColor = Colors.Green;

        await Assert.That(scatter.Color).IsEqualTo(Colors.Red);
        await Assert.That(scatter.MarkerStyle.FillColor).IsEqualTo(Colors.Red);
        await Assert.That(Drawn.Of(scatter.FillYAboveColor, scatter.FillYBelowColor, scatter.FillYColor)).IsEqualTo(Drawn.Of(Colors.Green, Colors.Green, Colors.Green));
        await Assert.That(scatter.Smooth).IsFalse();
        await Assert.That(Exactly.Same(scatter.SmoothTension, 0)).IsTrue();
        scatter.Smooth = true;
        await Assert.That(Exactly.Same(scatter.SmoothTension, 1)).IsTrue();
        scatter.SmoothTension = Tension;
        await Assert.That(Exactly.Same(scatter.SmoothTension, Tension)).IsTrue();
        scatter.Smooth = false;
        await Assert.That(scatter.PathStrategy).IsTypeOf<Straight>();
        scatter.ConnectStyle = (ConnectStyle)MaximumValue;
        await Assert.That(() => plot.DrawLayout()).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks every source of points lists them, bounds them, and finds the one under the pointer within the render range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterSources_DescribeTheirPoints()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(
            Gen.Int[0, DataSourceContractCases.Scatters.Length - 1],
            DataSourceContractCases.Heights,
            Gen.Int[0, DataSourceContractCases.Maximum - 1],
            Gen.Int[0, DataSourceContractCases.Maximum - 1],
            Drawn.Of),
            static input =>
        {
            var (which, ys, chosen, other) = input;
            var xs = DataSourceContractCases.Counting(ys.Length);
            var source = DataSourceContractCases.Scatters[which](xs, ys);
            var index = chosen % ys.Length;
            var points = source.GetScatterPoints();
            Coordinates at = new(index, ys[index]);
            var listed = points.Count == ys.Length && points[index].Equals(at);
            var (low, high) = DataSourceContractCases.Extremes(ys, 0, ys.Length - 1);
            var limits = source.GetLimits();
            var bounded = DataSourceContractCases.Near(source.GetLimitsX().Min, 0) && DataSourceContractCases.Near(source.GetLimitsX().Max, ys.Length - 1)
                && DataSourceContractCases.Near(source.GetLimitsY().Min, low) && DataSourceContractCases.Near(source.GetLimitsY().Max, high)
                && DataSourceContractCases.Near(limits.Left, 0) && DataSourceContractCases.Near(limits.Right, ys.Length - 1) && DataSourceContractCases.Near(limits.Bottom, low)
                && DataSourceContractCases.Near(limits.Top, high);

            using var plot = new Plot();
            plot.Axes.SetLimits(0, ys.Length, -DataSourceContractCases.Largest, DataSourceContractCases.Largest);
            _ = plot.GetImage(DataSourceContractCases.Size, DataSourceContractCases.Size);
            var details = plot.RenderManager.LastRender;
            var found = source.GetNearest(at, details, DataSourceContractCases.Size);
            var along = source.GetNearestX(at, details, DataSourceContractCases.Size);
            var nearest = found.Index == index && along.Index == index && DataSourceContractCases.Near(found.Y, ys[index]);

            var first = Math.Min(index, other % ys.Length);
            var last = Math.Max(index, other % ys.Length);
            source.MinRenderIndex = first;
            source.MaxRenderIndex = last;
            var (min, max) = DataSourceContractCases.Extremes(ys, first, last);
            var ranged = source.MinRenderIndex == first && source.MaxRenderIndex == last
                && DataSourceContractCases.Near(source.GetLimitsX().Min, first) && DataSourceContractCases.Near(source.GetLimitsX().Max, last)
                && DataSourceContractCases.Near(source.GetLimitsY().Min, min) && DataSourceContractCases.Near(source.GetLimitsY().Max, max)
                && source.GetNearestX(new(0, 0), details, DataSourceContractCases.Size * DataSourceContractCases.Size).Index >= first
                && source.GetNearest(new(ys.Length, 0), details, DataSourceContractCases.Size * DataSourceContractCases.Size).Index <= last;
            return listed && bounded && nearest && ranged;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every scatter source holds its points, reports their limits and finds the nearest one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterSources_AgreeWithTheirData()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(DataSourceMemberCases.Heights, Gen.Int[0, DataSourceMemberCases.Count - 1], Drawn.Of), static input =>
        {
            var (heights, chosen) = input;
            var xs = new double[DataSourceMemberCases.Count];
            var ys = new double[DataSourceMemberCases.Count];
            var points = new Coordinates[DataSourceMemberCases.Count];
            var wholes = new int[DataSourceMemberCases.Count];
            for (var index = 0; index < DataSourceMemberCases.Count; index++)
            {
                xs[index] = index;
                wholes[index] = index;
                ys[index] = heights[index];
                points[index] = new(index, heights[index]);
            }

            using var plot = new Plot();
            _ = plot.Add.ScatterPoints(xs, ys);
            using var image = plot.GetImage(DataSourceMemberCases.Side, DataSourceMemberCases.Side);
            var details = plot.RenderManager.LastRender;
            var target = points[chosen];
            var lowest = ys[0];
            var highest = ys[0];
            foreach (var value in ys)
            {
                lowest = Math.Min(lowest, value);
                highest = Math.Max(highest, value);
            }

            ScatterSourceDoubleArray doubles = new(xs, ys);
            ScatterSourceCoordinatesArray array = new(points);
            ScatterSourceCoordinatesList list = new([.. points]);
            ScatterSourceGenericArray<int, double> generic = new(wholes, ys);
            ScatterSourceGenericList<int, double> genericList = new([.. wholes], [.. ys]);
            var ok = true;
            foreach (var source in new IScatterSource[] { doubles, array, list, generic, genericList })
            {
                var all = source.GetScatterPoints();
                var near = ((IGetNearest)source).GetNearest(target, details, DataSourceMemberCases.Side);
                var across = ((IGetNearest)source).GetNearestX(new(chosen, highest), details, DataSourceMemberCases.Side);
                var limits = source.GetLimits();
                var x = source.GetLimitsX();
                var y = source.GetLimitsY();
                ok &= source.MinRenderIndex == 0 && source.MaxRenderIndex >= DataSourceMemberCases.Count - 1 && all.Count == DataSourceMemberCases.Count && all[chosen].Equals(target)
                    && near.Index == chosen && across.Index == chosen
                    && Math.Abs(x.Max - (DataSourceMemberCases.Count - 1)) < DataSourceMemberCases.Tolerance && Math.Abs(y.Min - lowest) < DataSourceMemberCases.Tolerance
                    && Math.Abs(y.Max - highest) < DataSourceMemberCases.Tolerance
                    && Math.Abs(limits.Right - x.Max) < DataSourceMemberCases.Tolerance && Math.Abs(limits.Top - y.Max) < DataSourceMemberCases.Tolerance;
                source.MinRenderIndex = 1;
                source.MaxRenderIndex = DataSourceMemberCases.Count - 1 - 1;
                ok &= source.GetScatterPoints().Count >= DataSourceMemberCases.Count - 1 - 1 && source.MinRenderIndex == 1;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every scatter source shows the points of its range, with limits that just hold them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterSources_ShowTheirRange()
    {
        var checks = PropertyCheck.Holds(DataSourceCases.Sorted, static input =>
        {
            var (points, first, last) = input;
            var shown = points[first..(last + 1)];
            var matches = true;
            foreach (var source in DataSourceCases.Scatters(points))
            {
                var data = (IDataSource)source;
                matches &= ReadsPoints(data, points, 1, 0);
                source.MinRenderIndex = first;
                source.MaxRenderIndex = last;
                matches &= DataSourceCases.Same(source.GetScatterPoints(), shown)
                    && DataSourceCases.Holds(source.GetLimits(), shown)
                    && source.GetLimitsX() == source.GetLimits().Rect.XRange
                    && source.GetLimitsY() == source.GetLimits().Rect.YRange
                    && data.GetRenderIndexRange() == new IndexRange(first, last)
                    && data.GetRenderIndexCount() == shown.Length
                    && FindsNext(data, points, first, last);
            }

            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks scatter sources with more of one coordinate than the other use only the pairs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnevenScatterSources_UseOnlyPairs()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ListViewCases.SampleValues, ListViewCases.SampleValues, Drawn.Of), static input =>
        {
            var (xs, ys) = input;
            var pairs = Math.Min(xs.Length, ys.Length);
            ScatterSourceDoubleArray plain = new(xs, ys);
            ScatterSourceGenericArray<double, double> array = new(xs, ys);
            ScatterSourceGenericList<double, double> list = new([.. xs], [.. ys]);
            return plain.MaxRenderIndex == pairs - 1
                && array.MaxRenderIndex == pairs - 1
                && ListViewCases.Holds(plain, xs, ys, pairs)
                && ListViewCases.Holds(array, xs, ys, pairs)
                && ListViewCases.Holds(list, xs, ys, pairs);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a scatter line finds the nearest index along X, or the one at or after the pointer when its points are in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scatter_FindsTheNearestIndex()
    {
        var inputs = Gen.Select(
            Gen.Int[-NearestPointCases.AxisLength, NearestPointCases.AxisLength].Array[1, NearestPointCases.MaximumCount],
            Gen.Int[-NearestPointCases.AxisLength, NearestPointCases.AxisLength],
            Gen.Int[1, NearestPointCases.MaximumOffset],
            Gen.Int[-NearestPointCases.MaximumOffset, NearestPointCases.MaximumOffset],
            Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (values, pointer, scale, offset) = input;
            var points = Array.ConvertAll(values, static value => new Coordinates(value, 0));
            using var plot = new Plot();
            var scatter = plot.Add.Scatter(points);
            scatter.ScaleX = scale;
            scatter.OffsetX = offset;

            var found = ((IDataSource)scatter).GetXClosestIndex(new(pointer, 0));
            var positions = Array.ConvertAll(values, value => (value * scale) + offset);
            var isSorted = true;
            var nearest = int.MaxValue;
            var next = int.MaxValue;
            for (var index = 0; index < positions.Length; index++)
            {
                isSorted &= index == 0 || positions[index] >= positions[index - 1];
                nearest = Math.Min(nearest, Math.Abs(positions[index] - pointer));
                next = positions[index] >= pointer ? Math.Min(next, positions[index]) : next;
            }

            return isSorted
                ? positions[found] == (next == int.MaxValue ? positions[^1] : next)
                : Math.Abs(positions[found] - pointer) == nearest;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a scatter line finds its nearest point when it is scaled, moved, out of order or only partly shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scatter_FindsTheNearestShownPoint()
    {
        var points = Gen.Select(Gen.Int[0, NearestPointCases.AxisLength], Gen.Int[0, NearestPointCases.AxisLength], static (x, y) => new Coordinates(x, y));
        var inputs =
            from values in points.Array[1, NearestPointCases.MaximumCount]
            from isSorted in Gen.Bool
            from first in Gen.Int[0, values.Length - 1]
            from last in Gen.Int[first, values.Length - 1]
            from scale in Gen.OneOf(Gen.Const(1), Gen.Int[1, NearestPointCases.MaximumOffset], Gen.Int[-NearestPointCases.MaximumOffset, -1])
            from offset in Gen.Int[-NearestPointCases.MaximumOffset, NearestPointCases.MaximumOffset]
            from pointer in points
            select Drawn.Of(isSorted ? Sort(values) : values, first, last, scale, offset, pointer);

        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            using var plot = new Plot();
            var scatter = plot.Add.Scatter(input.First);
            scatter.MinRenderIndex = input.Second;
            scatter.MaxRenderIndex = input.Third;
            scatter.ScaleX = input.Fourth;
            scatter.ScaleY = input.Fourth;
            scatter.OffsetX = input.Fifth;
            scatter.OffsetY = -input.Fifth;
            plot.Axes.SetLimits(0, NearestPointCases.AxisLength, 0, NearestPointCases.AxisLength);
            plot.DrawLayout(PlotWidth, PlotHeight);
            var area = plot.LastRender.DataRect;
            var perX = area.Width / (double)NearestPointCases.AxisLength;
            var perY = area.Height / (double)NearestPointCases.AxisLength;
            var nearest = double.PositiveInfinity;
            var nearestX = double.PositiveInfinity;
            for (var index = input.Second; index <= input.Third; index++)
            {
                nearest = Math.Min(nearest, GetDistance(index));
                nearestX = Math.Min(nearestX, GetDistanceX(index));
            }

            var found = scatter.GetNearest(input.Sixth, plot.LastRender, float.MaxValue);
            var foundX = scatter.GetNearestX(input.Sixth, plot.LastRender, float.MaxValue);
            return Math.Abs(GetDistance(found.Index) - nearest) < NearestPointCases.Tolerance && found.Coordinates == GetPoint(found.Index)
                && Math.Abs(GetDistanceX(foundX.Index) - nearestX) < NearestPointCases.Tolerance && foundX.Coordinates == GetPoint(foundX.Index)
                && found.Index >= input.Second && found.Index <= input.Third && foundX.Index >= input.Second && foundX.Index <= input.Third;

            Coordinates GetPoint(int index) => new((input.First[index].X * input.Fourth) + input.Fifth, (input.First[index].Y * input.Fourth) - input.Fifth);

            double GetDistanceX(int index) => Math.Abs(GetPoint(index).X - input.Sixth.X) * perX;

            double GetDistance(int index)
            {
                var up = (GetPoint(index).Y - input.Sixth.Y) * perY;
                return Math.Sqrt((GetDistanceX(index) * GetDistanceX(index)) + (up * up));
            }
        });

        await Assert.That(checks).IsGreaterThan(0);

        static Coordinates[] Sort(Coordinates[] values)
        {
            Coordinates[] sorted = [.. values];
            Array.Sort(sorted, static (first, second) => first.X.CompareTo(second.X));
            return sorted;
        }
    }

    /// <summary>Checks a scatter answers for a plain list of points as it would for a full data source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlainSources_AreReadThroughTheirPoints()
    {
        var number = Gen.Int[-ScatterSourceCases.Maximum, ScatterSourceCases.Maximum];
        var points = Gen.Select(number, number, Drawn.Of).Array[1, ScatterSourceCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(points, Gen.Int[1, ScatterSourceCases.Maximum], number, Drawn.Of), static input =>
        {
            var (pairs, scale, offset) = input;
            var values = Array.ConvertAll(pairs, static p => new Coordinates(p.First, p.Second));
            var scatter = new Scatter(new PointList(values)) { ScaleX = scale, ScaleY = scale, OffsetX = offset, OffsetY = -offset };
            IDataSource source = scatter;
            var last = values.Length - 1;
            var point = values[last];
            return source.Length == values.Length && source.PreferCoordinates && !source.IsSorted()
                && source.GetCoordinate(last) == point && Exactly.Same(source.GetX(last), point.X) && Exactly.Same(source.GetY(last), point.Y)
                && Exactly.Same(source.GetXScaled(last), (point.X * scale) + offset) && Exactly.Same(source.GetYScaled(last), (point.Y * scale) - offset)
                && scatter.GetIDataSource().Length == values.Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks scatter plots answer as data sources whether or not their source is one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scatters_AnswerAsDataSources()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            using var plot = new Plot();
            double[] rising = [0, size];
            double[] falling = [size, 0];
            var sorted = (IDataSource)plot.Add.Scatter(rising, rising);
            var unsorted = (IDataSource)plot.Add.Scatter(falling, falling);
            Coordinates[] points = [new(0, 0), new(size, size)];
            var plain = (IDataSource)plot.Add.Scatter(new FixedSource(points));
            Coordinates near = new(size, size);

            var found = plain.GetXClosestIndex(near) + sorted.GetXClosestIndex(near) + unsorted.GetXClosestIndex(near);
            var scaled = sorted.GetCoordinateScaled(1);
            return found == 1 + 1 && !unsorted.IsSorted() && sorted.GetX(1).CompareTo(size) == 0 && sorted.GetY(1).CompareTo(size) == 0
                && sorted.GetYScaled(1).CompareTo(size) == 0 && scaled.Equals(near);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a source without the wider data contract is still asked for its points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlainScatterSources_AnswerFromTheirPoints()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, OptionCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (size, ascending) = input;
            using var plot = new Plot();
            Coordinates[] points = ascending ? [new(0, 0), new(size, size)] : [new(size, size), new(0, 0)];
            var scatter = plot.Add.Scatter(new PointsOnly(points));
            plot.Axes.SetLimits(0, size, 0, size);
            plot.RenderInMemory(OptionCases.Side, OptionCases.Side);
            var data = (IDataSource)scatter;
            var nearest = scatter.Data.GetNearest(new(size, size), plot.RenderManager.LastRender, OptionCases.Side);
            return !data.IsSorted() && data.PreferCoordinates && Math.Abs(data.GetX(0) - points[0].X) < OptionCases.Tolerance && Math.Abs(data.GetY(0) - points[0].Y) < OptionCases.Tolerance
                && Math.Abs(data.GetYScaled(0) - points[0].Y) < OptionCases.Tolerance && data.GetCoordinate(0).Equals(points[0]) && nearest.IsReal;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A filled line, with points at 0, 1, 2 and so on.</summary>
    /// <param name="Ys">The values, some of which may be missing.</param>
    /// <param name="Baseline">The value at the base of the fill, before its offset.</param>
    /// <param name="Offset">The offset of the values.</param>
    /// <param name="Above">Whether to fill above the base.</param>
    /// <param name="Below">Whether to fill below the base.</param>
    /// <param name="ReversedX">Whether the horizontal axis runs backwards.</param>
    /// <param name="ReversedY">Whether the vertical axis runs backwards.</param>
    /// <param name="Gradient">The direction of a gradient, or <see langword="null"/> for plain colors.</param>
    private sealed record Fill(double[] Ys, int Baseline, int Offset, bool Above, bool Below, bool ReversedX, bool ReversedY, AxisGradientDirection? Gradient)
    {
        /// <summary>The width and height of the drawing.</summary>
        private const int Size = 64;

        /// <summary>The distance between the pixels to check.</summary>
        private const int Stride = 3;

        /// <summary>How far from an edge a pixel must be, in pixels.</summary>
        private const float Margin = 1.5F;

        /// <summary>The value at the end of the vertical axis.</summary>
        private const int Limit = MaximumValue + MaximumScale + MaximumScale + 1;

        /// <inheritdoc/>
        public override string ToString() =>
            $"[{string.Join(", ", Ys)}] + {Offset} from {Baseline}, above {Above}, below {Below}, reversed {ReversedX} {ReversedY}, gradient {Gradient}";

        /// <summary>Draws the fill and checks its pixels.</summary>
        /// <returns>Whether every pixel has the right color.</returns>
        internal bool IsDrawnRight()
        {
            using var plot = new Plot();
            plot.Layout.Frameless();
            plot.HideGrid();
            var xs = new double[Ys.Length];
            for (var index = 0; index < xs.Length; index++)
            {
                xs[index] = index;
            }

            var scatter = plot.Add.Scatter(xs, Ys);
            scatter.LineWidth = 0;
            scatter.MarkerSize = 0;
            scatter.OffsetY = Offset;
            scatter.FillY = true;
            scatter.FillYValue = Baseline;
            scatter.FillYAbove = Above;
            scatter.FillYBelow = Below;
            scatter.FillYAboveColor = Colors.Red;
            scatter.FillYBelowColor = Colors.Blue;
            if (Gradient is { } direction)
            {
                scatter.AxisGradientDirection = direction;
                scatter.ColorPositions.Add(new(Colors.Green, -Limit));
                scatter.ColorPositions.Add(new(Colors.Green, Limit));
            }

            var last = Ys.Length - 1;
            plot.Axes.SetLimits(ReversedX ? last : 0, ReversedX ? 0 : last, ReversedY ? Limit : -Limit, ReversedY ? -Limit : Limit);
            using var bitmap = new SKBitmap(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(bitmap);
            plot.Render(canvas, Size, Size);
            canvas.Flush();
            var pixels = bitmap.Pixels;
            for (var index = 0; index < pixels.Length; index += Stride)
            {
                if (GetColor(plot, index % Size, index / Size) is { } expected && Color.FromSKColor(pixels[index]) != expected)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Checks whether a span of values touches neither the base nor the line.</summary>
        /// <param name="bottom">The lowest value of the span.</param>
        /// <param name="top">The highest value of the span.</param>
        /// <param name="floor">The value at the base.</param>
        /// <param name="line">The values of the line.</param>
        /// <returns>Whether the span lies wholly on one side of each.</returns>
        private static bool IsClear(double bottom, double top, double floor, Stretch line) =>
            (bottom > floor || floor > top) && (line.IsMissing || top < line.Lowest || bottom > line.Highest);

        /// <summary>Works out the color of a pixel.</summary>
        /// <param name="plot">The plot.</param>
        /// <param name="column">The column of the pixel.</param>
        /// <param name="row">The row of the pixel.</param>
        /// <returns>The color, or <see langword="null"/> too near an edge to tell.</returns>
        private Color? GetColor(Plot plot, int column, int row)
        {
            // The line is measured over the whole pixel and its margin. Points sampled a pixel apart can sit on both
            // sides of a dip that is narrower than the gap between them, and then miss it.
            var first = plot.GetCoordinates(column - Margin, row - Margin);
            var second = plot.GetCoordinates(column + 1 + Margin, row + 1 + Margin);
            var bottom = Math.Min(first.Y, second.Y);
            var top = Math.Max(first.Y, second.Y);
            var floor = Baseline + Offset;

            // Nothing is under or over a missing line, so nothing is filled there.
            return GetStretch(Math.Min(first.X, second.X), Math.Max(first.X, second.X)) is { } line && IsClear(bottom, top, floor, line)
                ? GetFill(bottom > floor, top < line.Lowest, bottom > line.Highest)
                : null;
        }

        /// <summary>Works out the color of a place that is clear of every edge.</summary>
        /// <param name="isOverBase">Whether the place is over the base.</param>
        /// <param name="isUnderLine">Whether the place is under the line.</param>
        /// <param name="isOverLine">Whether the place is over the line.</param>
        /// <returns>The color.</returns>
        private Color GetFill(bool isOverBase, bool isUnderLine, bool isOverLine)
        {
            var (isFilled, plain) = isOverBase ? Drawn.Of(Above && isUnderLine, Colors.Red) : Drawn.Of(Below && isOverLine, Colors.Blue);
            var filled = Gradient is null ? plain : Colors.Green;
            return isFilled ? filled : Colors.White;
        }

        /// <summary>Finds the lowest and highest values of the line between two horizontal positions.</summary>
        /// <param name="left">The lower position.</param>
        /// <param name="right">The higher position.</param>
        /// <returns>The values, or <see langword="null"/> when the line is drawn over only part of the stretch.</returns>
        private Stretch? GetStretch(double left, double right)
        {
            var from = (int)Math.Floor(left);
            var to = (int)Math.Floor(right);
            var isDrawn = IsDrawn(from);
            for (var segment = from + 1; segment <= to; segment++)
            {
                if (IsDrawn(segment) != isDrawn)
                {
                    return null;
                }
            }

            if (!isDrawn)
            {
                return new(double.NaN, double.NaN);
            }

            var start = GetLine(from, left);
            var end = GetLine(to, right);
            var lowest = Math.Min(start, end);
            var highest = Math.Max(start, end);
            for (var point = from + 1; point <= to; point++)
            {
                lowest = Math.Min(lowest, Ys[point] + Offset);
                highest = Math.Max(highest, Ys[point] + Offset);
            }

            return new(lowest, highest);
        }

        /// <summary>Checks whether a line joins a point to the next one.</summary>
        /// <param name="segment">The index of the point.</param>
        /// <returns>Whether both points exist and have values.</returns>
        private bool IsDrawn(int segment) =>
            segment >= 0 && segment < Ys.Length - 1 && !double.IsNaN(Ys[segment]) && !double.IsNaN(Ys[segment + 1]);

        /// <summary>Gets the value of the line between a point and the next one.</summary>
        /// <param name="segment">The index of the point.</param>
        /// <param name="x">The horizontal position.</param>
        /// <returns>The value, with the offset.</returns>
        private double GetLine(int segment, double x) => Ys[segment] + ((Ys[segment + 1] - Ys[segment]) * (x - segment)) + Offset;

        /// <summary>The values a line takes over a horizontal stretch.</summary>
        /// <param name="Lowest">The lowest value, or not a number where no line is drawn.</param>
        /// <param name="Highest">The highest value, or not a number where no line is drawn.</param>
        private readonly record struct Stretch(double Lowest, double Highest)
        {
            /// <summary>Gets a value indicating whether no line is drawn over the stretch.</summary>
            internal bool IsMissing => double.IsNaN(Lowest);
        }
    }
}
