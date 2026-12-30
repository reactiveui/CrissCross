// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if PLOT_MAUI
namespace CrissCross.Maui.Plot.Tests;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <content>The turning of stream items into plot updates.</content>
public sealed partial class ReactivePlotSourcePropertyTests
{
    /// <summary>The name of the projected series.</summary>
    private const string ProjectedName = "Speed";

    /// <summary>The largest projected value tried.</summary>
    private const double LargestProjected = 1000;

    /// <summary>The most values in a projected item, and the most items.</summary>
    private const int MostProjected = 6;

    /// <summary>The shape of the projected updates.</summary>
    private static readonly ReactivePlotSource.SourceShape ProjectionShape = new(PlotType.Scatter, ReactivePlotUpdateKind.Replace, PlotXAxisKind.Ticks);

    /// <summary>Verifies that each subscription counts from zero and copies the values of every item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProjectUpdates_CountsFromZeroForEachSubscription()
    {
        Gen.Double[-LargestProjected, LargestProjected].Array[0, MostProjected].Array[0, MostProjected].Sample(static values =>
        {
            using var items = new Signal<double[]>();
            var source = ReactivePlotSource.ProjectUpdates(items, ProjectionShape, static x => new(ProjectedName, 0, x, x));
            var first = new List<ReactivePlotUpdate>();
            var second = new List<ReactivePlotUpdate>();
            using var one = source.Updates.Subscribe(first.Add);
            foreach (var value in values)
            {
                items.OnNext(value);
            }

            using var two = source.Updates.Subscribe(second.Add);
            foreach (var value in values)
            {
                items.OnNext(value);
            }

            var same = second.Count == values.Length;
            for (var i = 0; same && i < values.Length; i++)
            {
                var y = second[i].Y;
                same = second[i].Sequence == i && !ReferenceEquals(y, values[i]) && y.Count == values[i].Length;
                for (var j = 0; same && j < y.Count; j++)
                {
                    same = BitConverter.DoubleToInt64Bits(y[j]) == BitConverter.DoubleToInt64Bits(values[i][j]);
                }
            }

            return same;
        });
        await Assert.That(ProjectionShape.AxisKind).IsEqualTo(PlotXAxisKind.Ticks);
    }
}
