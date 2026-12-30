// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.StarAxes;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests that the short forms of members fill in the values their full forms take.</summary>
internal static class SharedShortFormCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Size = 200;

    /// <summary>A small count.</summary>
    internal const int Count = 4;

    /// <summary>A value on an axis.</summary>
    internal const double Value = 3;

    /// <summary>A larger value on an axis.</summary>
    internal const double Higher = 8;

    /// <summary>A size in pixels.</summary>
    internal const float Pixels = 6;

    /// <summary>The default size of a marker.</summary>
    internal const float MarkerSize = 10;

    /// <summary>Halves a length.</summary>
    internal const float Half = 2;

    /// <summary>Doubles a length.</summary>
    internal const int Twice = 2;

    /// <summary>Backs <see cref="SampleValues"/>.</summary>
    private static readonly double[] _sampleValues = [1, Value, Higher, Count];

    /// <summary>Gets some values.</summary>
    internal static double[] SampleValues => [.. _sampleValues];

    /// <summary>A signal of fixed values a user might add.</summary>
    /// <param name="values">The values.</param>
    internal sealed class ExposedConstSignal(double[] values) : SignalConstSource<double>(values, 1)
    {
        /// <summary>Gets the first sample.</summary>
        public double First => Ys[0];
    }

    /// <summary>A star axis a user might add.</summary>
    internal sealed class PlainSpokes : SpokedStarAxis
    {
        /// <inheritdoc/>
        public override LineStyle LineStyle { get; set; } = new() { Width = 1, Color = Colors.Black };

        /// <inheritdoc/>
        public override void Render(RenderPack rp, IAxes axes, double maxSpokeLength, int numSpokes, float rotationDegrees) =>
            RenderSpokes(rp, axes, maxSpokeLength, numSpokes, rotationDegrees);
    }

    /// <summary>Prices a user supplies.</summary>
    /// <param name="prices">The prices.</param>
    internal sealed class ListedPrices(List<OHLC> prices) : OHLCSourceBase
    {
        /// <inheritdoc/>
        public override int Count => prices.Count;

        /// <inheritdoc/>
        public override List<OHLC> GetOHLCs() => prices;
    }

    /// <summary>A signal a user supplies.</summary>
    /// <param name="values">The values.</param>
    internal sealed class ListedSignal(double[] values) : SignalSourceBase
    {
        /// <inheritdoc/>
        public override int Length => values.Length;

        /// <inheritdoc/>
        public override SignalRangeY GetLimitsY(int firstIndex, int lastIndex)
        {
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            for (var index = firstIndex; index <= lastIndex; index++)
            {
                low = Math.Min(low, values[index]);
                high = Math.Max(high, values[index]);
            }

            return new(low, high);
        }
    }
}
