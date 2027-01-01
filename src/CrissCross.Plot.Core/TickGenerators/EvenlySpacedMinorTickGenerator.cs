// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>Generates evenly spaced minor ticks between major ticks.</summary>
/// <param name="minorTickPerMajorTick">The number of minor tick intervals per major tick interval.</param>
[System.Diagnostics.DebuggerDisplay("EvenlySpacedMinorTickGenerator: {MinorTicksPerMajorTick}")]
public class EvenlySpacedMinorTickGenerator(double minorTickPerMajorTick) : IMinorTickGenerator
{
    /// <summary>The most positions that are collected without an array.</summary>
    private const int MostOnStack = 256;

    /// <summary>Gets or sets the number of minor tick intervals per major tick interval.</summary>
    public double MinorTicksPerMajorTick { get; set; } = minorTickPerMajorTick;

    /// <summary>Gets minor tick positions within the visible range.</summary>
    /// <param name="majorTicks">The positions of the major ticks.</param>
    /// <param name="visibleRange">The visible coordinate range.</param>
    /// <returns>The positions of minor ticks in the visible range.</returns>
    public IEnumerable<double> GetMinorTicks(double[] majorTicks, CoordinateRange visibleRange)
    {
        Span<double> reserved = stackalloc double[MostOnStack];
        var count = Collect(majorTicks, in visibleRange, MinorTicksPerMajorTick, reserved);
        if (count <= MostOnStack)
        {
            return reserved[..count].ToArray();
        }

        var minorTicks = new double[count];
        _ = Collect(majorTicks, in visibleRange, MinorTicksPerMajorTick, minorTicks);
        return minorTicks;
    }

    /// <summary>Collects the minor tick positions in view.</summary>
    /// <param name="majorTicks">The positions of the major ticks.</param>
    /// <param name="visibleRange">The visible coordinate range.</param>
    /// <param name="minorTicksPerMajorTick">The number of minor tick intervals per major tick interval.</param>
    /// <param name="found">Receives the positions, as many as it has room for.</param>
    /// <returns>The number of positions in view, which can be more than there was room for.</returns>
    internal static int Collect(double[]? majorTicks, in CoordinateRange visibleRange, double minorTicksPerMajorTick, Span<double> found)
    {
        if (majorTicks is null || majorTicks.Length < 2)
        {
            return 0;
        }

        var majorTickSpacing = majorTicks[1] - majorTicks[0];
        var minorTickSpacing = majorTickSpacing / minorTicksPerMajorTick;
        var count = 0;

        // The space before the first major tick has minor ticks too.
        for (var major = -1; major < majorTicks.Length; major++)
        {
            var majorTickPosition = major < 0 ? majorTicks[0] - majorTickSpacing : majorTicks[major];
            for (int i = 1; i < minorTicksPerMajorTick; i++)
            {
                var minorTickPosition = majorTickPosition + (minorTickSpacing * i);
                if (!visibleRange.Contains(minorTickPosition))
                {
                    continue;
                }

                if (count < found.Length)
                {
                    found[count] = minorTickPosition;
                }

                count++;
            }
        }

        return count;
    }
}
