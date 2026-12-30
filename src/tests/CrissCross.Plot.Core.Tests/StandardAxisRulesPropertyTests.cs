// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the rules of the standard axes over generated views.</summary>
public sealed partial class StandardAxisRulesPropertyTests
{
    /// <summary>The largest error a pixel rounded to a float may cause.</summary>
    private const double Tolerance = 0.01;

    /// <summary>Verifies a coordinate survives the trip to a pixel and back, on both axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixels_AndCoordinates_AreInverses()
    {
        var value = Gen.Int[-1000, 1000];
        var inputs = Gen.Select(value, value, Gen.Int[1, 1000], Gen.Int[1, 1000], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (position, min, span, size) = input;
            PixelRect area = new(0, size, size, 0);

            var across = StandardAxisRules.GetHorizontalPixel(position, min, span, area);
            var up = StandardAxisRules.GetVerticalPixel(position, min, span, area);

            return Math.Abs(StandardAxisRules.GetHorizontalCoordinate(across, min, span, area) - position) < Tolerance
                && Math.Abs(StandardAxisRules.GetVerticalCoordinate(up, min, span, area) - position) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Verifies a color reaches every part of an axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyColor_ReachesEveryPart()
    {
        var channel = Gen.Byte;

        var checks = PropertyCheck.Holds(Gen.Select(channel, channel, channel, Drawn.Of), static input =>
        {
            Color color = new(input.First, input.Second, input.Third);
            using var plot = new Plot();
            var axis = plot.Axes.AddLeftAxis();

            StandardAxisRules.ApplyColor(axis, color);

            return axis.Label.ForeColor == color && axis.TickLabelStyle.ForeColor == color && axis.MajorTickStyle.Color == color
                && axis.MinorTickStyle.Color == color && axis.FrameLineStyle.Color == color;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
