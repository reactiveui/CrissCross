// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>Generates logarithmically spaced minor ticks within each visible decade.</summary>
[System.Diagnostics.DebuggerDisplay("LogDecadeMinorTickGenerator: {TicksPerDecade}")]
public class LogDecadeMinorTickGenerator : IMinorTickGenerator
{
    /// <summary>The base used to distribute ticks within each decade.</summary>
    private const int DecimalBase = 10;

    /// <summary>Gets or sets the number of tick positions in each decade.</summary>
    public int TicksPerDecade { get; set; } = DecimalBase;

    /// <summary>Gets or sets the limits for the ticks. <see langword="null"/> follows <see cref="PlotResourceLimits.Default"/>.</summary>
    public PlotResourceLimits? ResourceLimits { get; set; }

    /// <summary>Gets minor tick positions within the visible range.</summary>
    /// <param name="majorTicks">The major tick positions.</param>
    /// <param name="visibleRange">The visible coordinate range.</param>
    /// <returns>The generated minor tick positions.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <c>offsetCount &lt; 0</c>.</exception>
    public IEnumerable<double> GetMinorTicks(double[] majorTicks, CoordinateRange visibleRange)
    {
        var minDecadeTick = Math.Floor(visibleRange.Min);
        var maxDecadeTick = Math.Ceiling(visibleRange.Max);

        if (minDecadeTick >= maxDecadeTick)
        {
            return [];
        }

        var offsetCount = TicksPerDecade - 1;
        if (offsetCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(TicksPerDecade));
        }

        // Precalculate the log-distributed offset positions between decades.
        // A view of very many decades would need more minor ticks than can be drawn, so it has none.
        var decades = maxDecadeTick - minDecadeTick + 1;
        if (!(decades * offsetCount <= (ResourceLimits ?? PlotResourceLimits.Default).MaximumMinorTicks))
        {
            return [];
        }

        List<double> minorTickOffsets = [];
        for (int tick = 1; tick <= offsetCount; tick++)
        {
            minorTickOffsets.Add(Math.Log10((double)(tick * DecimalBase) / TicksPerDecade));
        }

        // Iterate decades and collect minor ticks with offsets.
        List<double> minorTicks = [];

        // Counting with a whole number ends even where adding one to the decade no longer changes it.
        for (var decade = 0; decade < decades; decade++)
        {
            var major = minDecadeTick + decade;
            foreach (var offset in minorTickOffsets)
            {
                minorTicks.Add(major + offset);
            }
        }

        return minorTicks;
    }
}
