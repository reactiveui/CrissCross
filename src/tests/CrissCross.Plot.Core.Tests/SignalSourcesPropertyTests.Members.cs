// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalSources</c>.</summary>
public sealed partial class SignalSourcesPropertyTests
{
    /// <summary>Checks a column of pixels reaches from the lowest to the highest sample under it, or has no data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreatePixelColumn_SummarisesTheSamplesUnderIt()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-Reach, Reach].Array[Two, 40], Gen.Int[0, PictureSide], static (a, b) => new ColumnCase(a, b)), static input =>
        {
            var values = Array.ConvertAll(input.Values, static v => (double)v);
            var source = new SignalSourceDouble(values, 1);
            using var plot = new Plot();
            plot.Axes.SetLimits(-Five, values.Length + Five, -Reach, Reach);
            _ = plot.GetImage(PictureSide, PictureSide);
            var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = plot.LastRender.DataRect };
            var index = input.Column % (int)axes.DataRect.Width;
            var column = SignalSources.CreatePixelColumn(source, axes, index);
            var pixel = axes.DataRect.Left + index;
            var from = axes.GetCoordinateX(pixel);
            var to = axes.GetCoordinateX(pixel + 1);
            if (to < 0 || from >= values.Length)
            {
                return !column.HasData && Exactly.Same(column.X, pixel);
            }

            var first = Math.Clamp((int)Math.Floor(from), 0, values.Length - 1);
            var last = Math.Clamp((int)Math.Floor(to), 0, values.Length - 1);
            var low = double.MaxValue;
            var high = double.MinValue;
            for (var i = first; i <= last; i++)
            {
                low = Math.Min(low, values[i]);
                high = Math.Max(high, values[i]);
            }

            return column.HasData && Exactly.Same(column.Enter, axes.GetPixelY(values[first])) && Exactly.Same(column.Exit, axes.GetPixelY(values[last]))
                && Exactly.Same(column.Bottom, axes.GetPixelY(low)) && Exactly.Same(column.Top, axes.GetPixelY(high));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A signal and a column of the picture.</summary>
    /// <param name="Values">The samples.</param>
    /// <param name="Column">The column.</param>
    private readonly record struct ColumnCase(int[] Values, int Column);
}
