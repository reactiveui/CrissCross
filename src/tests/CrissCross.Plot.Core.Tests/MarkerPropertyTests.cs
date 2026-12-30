// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlotCases;
using static CrissCross.Plot.Core.Tests.ShapeCatalogueCases;
using static CrissCross.Plot.Core.Tests.StyleCases;
using Marker = CrissCross.Plot.Plottables.Marker;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Marker"/>.</summary>
public sealed partial class MarkerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Marker(),
                SettingCheck.Of<Marker, Color>(
                    nameof(Marker.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<Marker, float>(
                    nameof(Marker.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();

    /// <summary>Checks each way of removing takes away exactly what it names.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Removing_TakesAwayWhatItNames()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, PlotCases.Maximum], Gen.Int[1, PlotCases.Maximum], Gen.Int[0, PlotCases.Maximum], Drawn.Of), static input =>
        {
            var (markers, lines, way) = input;
            using var plot = new Plot();
            var first = plot.Add.Marker(0, 0);
            for (var index = 1; index < markers; index++)
            {
                _ = plot.Add.Marker(index, index);
            }

            for (var index = 0; index < lines; index++)
            {
                _ = plot.Add.HorizontalLine(index);
            }

            var total = markers + lines;
            var listed = PlotCases.Count(plot.PlottableList) == total && PlotCases.Count(plot.PlottableList.FindAll(static item => item is Marker)) == markers;
            switch (way)
            {
                case 0:
                {
                    plot.Remove((IPlottable)first);
                    return listed && PlotCases.Count(plot.PlottableList) == total - 1;
                }

                case 1 or PlotCases.Two:
                {
                    plot.Remove<Marker>(static _ => true);
                    return listed && PlotCases.Count(plot.PlottableList) == lines;
                }

                case PlotCases.Two + 1:
                {
                    plot.Remove<Marker>(static marker => marker.X > 0);
                    return listed && PlotCases.Count(plot.PlottableList) == lines + 1;
                }

                case PlotCases.Two + PlotCases.Two:
                {
                    plot.Remove<HorizontalLine>(static _ => true);
                    return listed && PlotCases.Count(plot.PlottableList) == markers;
                }

                case PlotCases.Two + PlotCases.Two + 1:
                {
                    return listed && RemovesPanelsAndAxes(plot);
                }

                default:
                {
                    plot.Clear();
                    return listed && PlotCases.Count(plot.PlottableList) == 0;
                }
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a marker is drawn where it is put.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_AreDrawnWhereTheyArePut()
    {
        var inputs = Gen.Select(Gen.Enum<MarkerShape>(), Gen.Int[ShapeCatalogueCases.Low, ShapeCatalogueCases.High], Gen.Int[ShapeCatalogueCases.Low, ShapeCatalogueCases.High], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (shape, x, y) = input;
            var (count, centreX, centreY) = Measure(DrawMarker(shape, x, y));
            return shape == MarkerShape.None
                ? count == 0
                : count > 0 && Math.Abs(centreX - x) <= ShapeCatalogueCases.Slack && Math.Abs(centreY - y) <= ShapeCatalogueCases.Slack;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a marker keeps what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Markers_KeepTheirStyle()
    {
        var checks = PropertyCheck.Holds(StyleCases.Inputs, static input =>
        {
            using var plot = new Plot();
            if (Subject(plot, input.Subject) is not IHasMarker item)
            {
                return true;
            }

            var style = new MarkerStyle();
            item.MarkerStyle = style;
            item.MarkerShape = MarkerShape.OpenSquare;
            item.MarkerSize = input.Number;
            item.MarkerLineWidth = input.Number;
            item.MarkerColor = StyleCases.SampleColors[input.First];
            var whole = item.MarkerColor.Equals(StyleCases.SampleColors[input.First]);
            item.MarkerFillColor = StyleCases.SampleColors[input.Second];
            item.MarkerLineColor = StyleCases.SampleColors[input.First];
            return whole && ReferenceEquals(item.MarkerStyle, style) && item.MarkerShape == MarkerShape.OpenSquare && style.Shape == MarkerShape.OpenSquare
                && StyleCases.Near(item.MarkerSize, input.Number) && StyleCases.Near(item.MarkerLineWidth, input.Number)
                && item.MarkerFillColor.Equals(StyleCases.SampleColors[input.Second]) && item.MarkerLineColor.Equals(StyleCases.SampleColors[input.First]);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
