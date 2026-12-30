// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PolarAxisCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Spread</c>.</summary>
public sealed class SpreadPropertyTests
{
    /// <summary>Checks circles are spread evenly out to the largest radius, which sets the limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Circles_AreSpreadToTheLargestRadius()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, LargestRadius], Gen.Int[1, PolarAxisCases.Maximum], Drawn.Of), static input =>
        {
            var (tenths, count) = input;
            var radius = tenths / PolarAxisCases.Tenths;
            PolarAxis axis = new();
            var empty = axis.GetAxisLimits().Equals(AxisLimits.NoLimits);
            axis.SetCircles(radius, count);
            var limits = axis.GetAxisLimits();
            var spread = axis.Circles.Count == count;
            for (var index = 0; index < axis.Circles.Count; index++)
            {
                spread &= Math.Abs(axis.Circles[index].Radius - (radius * (index + 1) / count)) < PolarAxisCases.Tolerance;
            }

            return empty && spread && Math.Abs(limits.Right - radius) < PolarAxisCases.Tolerance && Math.Abs(limits.Bottom + radius) < PolarAxisCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new PolarAxis().SetCircles([1], [])).Throws<ArgumentException>();
    }

    /// <summary>Checks spokes are spread evenly round the circle, labelled with their angle or with the given text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task Spokes_AreSpreadRoundTheCircle()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, PolarAxisCases.Maximum], Gen.Int[1, LargestRadius], Gen.Bool, Drawn.Of), static input =>
        {
            var (count, tenths, degrees) = input;
            var length = tenths / PolarAxisCases.Tenths;
            PolarAxis axis = new();
            axis.SetSpokes(count, length, degrees);
            var spread = axis.Spokes.Count == count;
            for (var index = 0; index < count; index++)
            {
                var angle = (double)PolarAxisCases.FullTurn / count * index;
                var label = degrees ? angle.ToString(CultureInfo.CurrentCulture) : null;
                spread &= Math.Abs(axis.Spokes[index].Angle.Degrees - angle) < PolarAxisCases.Tolerance
                    && string.Equals(axis.Spokes[index].LabelText, label, StringComparison.Ordinal);
            }

            var names = new string[count];
            Array.Fill(names, "spoke");
            axis.SetSpokes(names, length);
            spread &= axis.Spokes.Count == count && axis.Spokes[^1].LabelText == "spoke";
            axis.SetSpokes(count, length);
            return spread && axis.Spokes.Count == count && axis.GetAxisLimits().Right >= length;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new PolarAxis().SetSpokes([default], 1, [])).Throws<ArgumentException>();
    }
}
