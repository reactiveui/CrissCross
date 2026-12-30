// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Polygon</c>.</summary>
public sealed partial class PolygonPropertyTests
{
    /// <summary>Checks the text holds the legend text, when there is one, and the number of points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToString_NamesTheTextAndThePointCount()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[Three, Reach], Gen.Bool, static (count, named) => new PolygonCase(count, named)), static input =>
        {
            var points = new Coordinates[input.Count];
            for (var i = 0; i < points.Length; i++)
            {
                points[i] = new(i, i % Two);
            }

            var polygon = new Polygon(points) { LegendText = input.Named ? "shape" : string.Empty };
            var text = polygon.ToString();
            return text.Contains("(shape)", StringComparison.Ordinal) == input.Named && text.EndsWith($"with {input.Count} points", StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A number of points and whether the shape is named.</summary>
    /// <param name="Count">The number.</param>
    /// <param name="Named">Whether it is named.</param>
    private readonly record struct PolygonCase(int Count, bool Named);
}
