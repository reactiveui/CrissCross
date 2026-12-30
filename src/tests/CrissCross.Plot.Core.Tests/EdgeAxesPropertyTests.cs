// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks finding an axis on an edge over generated sets of axes.</summary>
public sealed class EdgeAxesPropertyTests
{
    /// <summary>The message of the failure.</summary>
    private const string Missing = "No axis there.";

    /// <summary>Verifies the search matches a scan of the axes, and fails when the scan finds nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task First_AnyAxes_MatchesAScan()
    {
        var inputs = Gen.Select(Gen.Bool.Array[0, 6], Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            using var plot = new Plot();
            List<IYAxis> axes = [];
            foreach (var right in input.First)
            {
                axes.Add(right ? plot.Axes.AddRightAxis() : plot.Axes.AddLeftAxis());
            }

            var edge = input.Second ? Edge.Right : Edge.Left;
            var expected = Array.IndexOf(input.First, input.Second);
            if (expected >= 0)
            {
                return ReferenceEquals(EdgeAxes.First(axes, edge, Missing), axes[expected]);
            }

            try
            {
                _ = EdgeAxes.First(axes, edge, Missing);
                return false;
            }
            catch (InvalidOperationException error)
            {
                return error.Message == Missing;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
