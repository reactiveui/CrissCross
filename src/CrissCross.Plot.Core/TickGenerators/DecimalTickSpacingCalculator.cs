// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>Calculates decimal tick positions for an axis.</summary>
[System.Diagnostics.DebuggerDisplay("DecimalTickSpacingCalculator: {MaximumTickCount}")]
public class DecimalTickSpacingCalculator
{
    /// <summary>The most tick positions that are collected on the stack. An axis seldom has room for more.</summary>
    private const int MostTicksOnStack = 64;

    /// <summary>The fewest major ticks, which is what it takes to show the spacing.</summary>
    private const int FewestTicks = 2;

    /// <summary>Gets or sets the maximum number of ticks to calculate.</summary>
    public int MaximumTickCount { get; set; } = 1000;

    /// <summary>Generates tick positions that fit the range and available label space.</summary>
    /// <param name="range">The coordinate range.</param>
    /// <param name="axisLength">The length of the axis in pixels.</param>
    /// <param name="maxLabelLength">The maximum label length in pixels.</param>
    /// <returns>The generated major tick positions.</returns>
    public double[] GenerateTickPositions(CoordinateRange range, PixelLength axisLength, PixelLength maxLabelLength)
    {
        // The candidates start a step early and end late, because the remainder that places them can round to a whole step.
        const int CandidateTickAdjustment = 3;

        var tickSpacing = GetIdealTickSpacing(range, axisLength, maxLabelLength);

        var firstTickOffset = range.Min % tickSpacing;
        var tickCount = (int)(range.Length / tickSpacing) + CandidateTickAdjustment;
        tickCount = Math.Min(MaximumTickCount, tickCount);
        tickCount = Math.Max(1, tickCount);

        var majorTickPositions = tickCount <= MostTicksOnStack ? stackalloc double[MostTicksOnStack] : new double[tickCount];
        var found = 0;
        for (int i = -1; i <= tickCount && found < tickCount; i++)
        {
            var position = PullToEnd(range.Min - firstTickOffset + (tickSpacing * i), range);
            if (!range.Contains(position))
            {
                continue;
            }

            majorTickPositions[found] = position;
            found++;
        }

        if (found < FewestTicks)
        {
            var firstTick = found > 0 ? majorTickPositions[0] : (range.Min - firstTickOffset);
            return [firstTick, (firstTick + tickSpacing)];
        }

        return majorTickPositions[..found].ToArray();
    }

    /// <summary>
    /// Moves a position that is a hair past an end of the range onto that end. Adding up steps can land there when the end is itself
    /// a tick, which would lose that tick.
    /// </summary>
    /// <param name="position">The position.</param>
    /// <param name="range">The coordinate range.</param>
    /// <returns>The end of the range, or the position when it is not that close to one.</returns>
    internal static double PullToEnd(double position, in CoordinateRange range)
    {
        const double RoundingTolerance = 1e-15;

        var rounding = Math.Max(Math.Abs(range.Min), Math.Abs(range.Max)) * RoundingTolerance;
        if (position > range.Max && position - range.Max <= rounding)
        {
            return range.Max;
        }

        return position < range.Min && range.Min - position <= rounding ? range.Min : position;
    }

    /// <summary>Calculates the spacing between major ticks.</summary>
    /// <param name="range">The coordinate range.</param>
    /// <param name="axisLength">The length of the axis in pixels.</param>
    /// <param name="maxLabelLength">The maximum label length in pixels.</param>
    /// <returns>The selected tick spacing.</returns>
    private double GetIdealTickSpacing(in CoordinateRange range, PixelLength axisLength, PixelLength maxLabelLength)
    {
        const int Radix = 10;
        const double HalvingDivisor = 2;
        const double FractionalDecimalDivisor = 2.5;
        const uint DivisorCount = 3;
        const double SmallLabelThreshold = 10;
        const double SmallLabelSpacingScale = 2;
        const double MediumLabelThreshold = 25;
        const double MediumLabelSpacingScale = 1.5;
        const double LargeLabelSpacingScale = 1.2;

        var targetTickCount = (int)(axisLength.Length / maxLabelLength.Length) + 1;

        double neededSpacePerTick = maxLabelLength.Length;
        if (neededSpacePerTick < SmallLabelThreshold)
        {
            neededSpacePerTick *= SmallLabelSpacingScale;
        }
        else if (neededSpacePerTick < MediumLabelThreshold)
        {
            neededSpacePerTick *= MediumLabelSpacingScale;
        }
        else
        {
            neededSpacePerTick *= LargeLabelSpacingScale;
        }

        // Each spacing is smaller than the last, so the last one that leaves room for the labels is the densest that is suitable.
        var exponent = (int)Math.Log(range.Length, Radix) + 1;
        var spacing = Math.Pow(Radix, exponent);
        var densest = spacing;
        var isTooDense = false;
        for (uint tried = 1; tried < MaximumTickCount && !isTooDense; tried++)
        {
            spacing /= tried % DivisorCount == DivisorCount - 1 ? FractionalDecimalDivisor : HalvingDivisor;
            var spaces = range.Length / spacing;
            isTooDense = (int)spaces > targetTickCount;
            if (axisLength.Length / spaces > neededSpacePerTick)
            {
                densest = spacing;
            }
        }

        return densest;
    }
}
