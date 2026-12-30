// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisRules;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.TickGenerators;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the last unusual states of snapping, sources, input and plottables.</summary>
internal static class SharedTailContractCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Side = 200;

    /// <summary>The number of halves in a whole.</summary>
    internal const int Half = 2;

    /// <summary>The middle of a drawing.</summary>
    internal const int Middle = Side / Half;

    /// <summary>The largest generated number.</summary>
    internal const int Most = 30;

    /// <summary>Half of the largest generated number.</summary>
    internal const int HalfOfMost = 15;

    /// <summary>The heaviest named font weight.</summary>
    internal const int HeaviestWeight = 1000;

    /// <summary>The gap between named font weights.</summary>
    internal const int WeightStep = 100;

    /// <summary>A view far from any data.</summary>
    internal const double Far = 1e9;

    /// <summary>Asks a view of one value for the places before and after it.</summary>
    /// <param name="size">The value.</param>
    /// <returns>The number refused.</returns>
    internal static int RefusedIndexes(int size)
    {
        var view = new double[] { size }.TakeView(1);
        var refused = 0;
        foreach (var index in (int[])[-1, 1])
        {
            try
            {
                _ = view[index];
            }
            catch (ArgumentOutOfRangeException)
            {
                refused++;
            }
        }

        return refused;
    }

    /// <summary>Snaps a view whose end has moved, using made up ticks.</summary>
    /// <param name="size">The size of the view.</param>
    /// <param name="ticks">Makes the ticks for the nth time they are asked for, given the size.</param>
    /// <returns>The range afterwards.</returns>
    internal static CoordinateRange Snap(int size, Func<int, int, Tick[]> ticks)
    {
        using var plot = new Plot();
        plot.Axes.SetLimitsX(0, size);
        plot.RenderInMemory(Side, Side);
        plot.Axes.Bottom.TickGenerator = new CountedTicks(ticks, size);
        plot.Axes.SetLimitsX(0, size + 1);
        using var surface = Drawing.CreateSurface(Side, Side);
        using RenderPack pack = new(plot, new(0, Side, Side, 0), surface.Canvas);
        TickSnapping.Snap(pack, plot.Axes.Bottom, Side, true, false);
        return plot.Axes.Bottom.Range;
    }

    /// <summary>Gets every axis left on a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The axes.</returns>
    internal static IAxis[] AllAxes(Plot plot)
    {
        List<IAxis> axes = [];
        foreach (var axis in plot.Axes.GetAxes())
        {
            axes.Add(axis);
        }

        return [.. axes];
    }

    /// <summary>Makes new ticks each time they are regenerated.</summary>
    /// <param name="ticks">Makes the ticks.</param>
    /// <param name="size">The size of the view.</param>
    internal sealed class CountedTicks(Func<int, int, Tick[]> ticks, int size) : ITickGenerator
    {
        /// <summary>The size of the view.</summary>
        private readonly int _size = size;

        /// <summary>The times the ticks were asked for.</summary>
        private int _calls;

        /// <summary>Gets the ticks.</summary>
        public Tick[] Ticks { get; private set; } = [];

        /// <summary>Gets or sets the most ticks.</summary>
        public int MaxTickCount { get; set; } = int.MaxValue;

        /// <summary>Makes the ticks again.</summary>
        /// <param name="range">The view.</param>
        /// <param name="edge">The edge.</param>
        /// <param name="size">The length.</param>
        /// <param name="paint">The paint.</param>
        /// <param name="labelStyle">The labels.</param>
        public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
        {
            _calls++;
            Ticks = ticks(_calls, _size);
        }
    }

    /// <summary>A date axis that lets a numeric generator stand in for its own.</summary>
    internal sealed class NumericDateAxis : DateTimeXAxis
    {
        /// <summary>Gets or sets a generator that knows nothing of dates.</summary>
        public override ITickGenerator TickGenerator { get; set; } = new NumericAutomatic();
    }

    /// <summary>A scatter source that offers its points and nothing more.</summary>
    /// <param name="points">The points.</param>
    internal sealed class FixedSource(Coordinates[] points) : IScatterSource
    {
        /// <summary>Gets or sets the first index drawn.</summary>
        public int MinRenderIndex { get; set; }

        /// <summary>Gets or sets the last index drawn.</summary>
        public int MaxRenderIndex { get; set; } = int.MaxValue;

        /// <summary>Gets the points.</summary>
        /// <returns>The points.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IReadOnlyList<Coordinates> GetScatterPoints() => points;

        /// <summary>Gets the limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetLimits() => AxisLimits.NoLimits;

        /// <summary>Gets the horizontal limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CoordinateRange GetLimitsX() => CoordinateRange.NoLimits;

        /// <summary>Gets the vertical limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CoordinateRange GetLimitsY() => CoordinateRange.NotSet;

        /// <summary>Finds no point.</summary>
        /// <param name="location">The place.</param>
        /// <param name="renderInfo">The drawing.</param>
        /// <param name="maxDistance">The reach.</param>
        /// <returns>No point.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance) => DataPoint.None;

        /// <summary>Finds no point across.</summary>
        /// <param name="location">The place.</param>
        /// <param name="renderInfo">The drawing.</param>
        /// <param name="maxDistance">The reach.</param>
        /// <returns>No point.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance) => GetNearest(location, renderInfo, maxDistance);
    }
}
