// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SourceCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalXYSourceGenericList</c>.</summary>
public sealed partial class SignalXYSourceGenericListPropertyTests
{
    /// <summary>The largest pixel position in a generated line.</summary>
    private const int MaximumPosition = 50;

    /// <summary>Checks sources with sorted positions bound, look up and search like the arrays, lying either way round.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortedSources_AnswerLikeTheirArrays()
    {
        var details = Details();
        var checks = PropertyCheck.Holds(Gen.Select(SourceCases.SamplePoints, SourceCases.SampleSearch, Gen.Int[0, SortedKinds - 1], Placed, Gen.Bool, Drawn.Of), input =>
        {
            var (points, search, kind, placed, rotated) = input;
            var across = Math.Abs(SourceCases.Scales[placed.First]);
            var scale = SourceCases.Scales[placed.Second];
            var xs = new double[points.Length];
            var ys = new double[points.Length];
            var position = -(double)points.Length;
            for (var index = 0; index < xs.Length; index++)
            {
                // Positions rise by at least a half.
                position += (Math.Abs(points[index].First) + 1) / SourceCases.Halves;
                xs[index] = position;
                ys[index] = points[index].Second;
            }

            var (min, max) = SourceCases.Shown(points.Length, search.Fourth, search.Fifth);
            var source = SourceCases.Sorted(kind, xs, ys);
            source.MinimumIndex = min;
            source.MaximumIndex = max;
            source.XScale = across;
            source.XOffset = placed.Third;
            source.YScale = scale;
            source.YOffset = placed.Fourth;
            source.Rotated = rotated;
            var shown = new Drawn<double, double>[max - min + 1];
            for (var index = 0; index < shown.Length; index++)
            {
                var along = (xs[min + index] * across) + placed.Third;
                var value = (ys[min + index] * scale) + placed.Fourth;
                shown[index] = rotated ? new(value, along) : new(along, value);
            }

            var limits = source.GetAxisLimits();
            var (left, right, bottom, top) = SourceCases.Extremes(shown);
            var location = new Coordinates(search.First, search.Second);
            var plottable = new CrissCross.Plot.Plottables.SignalXY(source);
            return SourceCases.Near(Math.Min(limits.Left, limits.Right), left) && SourceCases.Near(Math.Max(limits.Left, limits.Right), right)
                && SourceCases.Near(Math.Min(limits.Bottom, limits.Top), bottom) && SourceCases.Near(Math.Max(limits.Bottom, limits.Top), top)
                && Looks(source, xs, ys, Drawn.Of(min, max), search, placed)
                && SourceCases.Nearest((IGetNearest)source, shown, min, search, details)
                && SourceCases.Agrees(plottable.GetNearest(location, details, SourceCases.Reaches[search.Third]), shown, min, search, details, false)
                && SourceCases.Agrees(plottable.GetNearestX(location, details, SourceCases.Reaches[search.Third]), shown, min, search, details, true);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks sources refuse unpaired values, and refuse to draw values that go backwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidValues_AreRefused()
    {
        var scene = new SignalScene([1, 0], [0, 0], 1, 0, 0, 1, ConnectStyle.Straight, false, -MaximumPosition, MaximumPosition);
        var source = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));

        await Assert.That(static () => new SignalXYSourceDoubleArray([1], [])).Throws<ArgumentException>();
        await Assert.That(static () => new SignalXYSourceGenericArray<int, int>([1], [])).Throws<ArgumentException>();
        await Assert.That(static () => new SignalXYSourceGenericList<int, int>([1], [])).Throws<ArgumentException>();
        await Assert.That(() => scene.Draw((pack, axes) => source.GetPixelsToDraw(pack, axes, scene.Style).Count > 0)).Throws<InvalidDataException>();
    }
}
