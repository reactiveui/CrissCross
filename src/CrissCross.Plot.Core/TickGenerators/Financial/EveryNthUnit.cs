// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators.Financial;

/// <summary>Generates financial ticks at regular index intervals.</summary>
[System.Diagnostics.DebuggerDisplay("EveryNthUnit: {PlaceEveryNthUnit}")]
public class EveryNthUnit : IFinancialTickGenerator
{
    /// <summary>Initializes a new instance of the <see cref="EveryNthUnit"/> class.</summary>
    /// <param name="placeEveryNthUnit">The number of date indices between ticks.</param>
    /// <param name="startIndex">The first date index to use, or -1 to begin at the view boundary.</param>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not above zero.</exception>
    public EveryNthUnit(int placeEveryNthUnit, int startIndex)
    {
        // Ticks are placed by stepping forward, which never ends without a forward step.
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(placeEveryNthUnit);
        PlaceEveryNthUnit = placeEveryNthUnit;
        StartIndex = startIndex;
    }

    /// <summary>Gets the number of date indices between ticks.</summary>
    private int PlaceEveryNthUnit { get; }

    /// <summary>Gets or sets the first date index used when generating ticks.</summary>
    private int StartIndex { get; set; }

    /// <summary>Gets labeled ticks at the configured interval within the visible range.</summary>
    /// <param name="dateTimes">The date values represented by the axis.</param>
    /// <param name="minIndexInView">The first date index in view.</param>
    /// <param name="maxIndexInView">The last date index in view.</param>
    /// <returns>Tick positions paired with their labels.</returns>
    public List<FinancialTick> GetTicks(DateTimeOffset[] dateTimes, int minIndexInView, int maxIndexInView)
    {
        List<FinancialTick> ticks = [];

        if (StartIndex == -1)
        {
            StartIndex = minIndexInView;
        }

        while (StartIndex < minIndexInView)
        {
            StartIndex += PlaceEveryNthUnit;
        }

        if ((StartIndex - minIndexInView) >= PlaceEveryNthUnit)
        {
            var multiplier = (StartIndex - minIndexInView) / PlaceEveryNthUnit;
            StartIndex -= multiplier * PlaceEveryNthUnit;
        }

        for (int i = StartIndex; i <= maxIndexInView; i += PlaceEveryNthUnit)
        {
            var dt = dateTimes[i];
            var idx = i - PlaceEveryNthUnit;
            if (idx < 0)
            {
                ticks.Add(new(i, DateLabels.FormatGregorianPeriod(dt, "MMM - MM")));
            }
            else if (dt.Ticks / TimeSpan.TicksPerDay > dateTimes[idx].Ticks / TimeSpan.TicksPerDay)
            {
                // The day of the month alone falls when a new month starts, so whole dates are compared.
                if (dt.Month != dateTimes[idx].Month || dt.Year != dateTimes[idx].Year)
                {
                    ticks.Add(new(i, DateLabels.FormatGregorianPeriod(dt, "MMM - MM")));
                }
                else
                {
                    ticks.Add(new(i, DateLabels.FormatGregorianPeriod(dt, "ddd - dd")));
                }
            }
            else
            {
                ticks.Add(new(i, DateLabels.FormatGregorianPeriod(dt, "HH:mm:ss")));
            }
        }

        return ticks;
    }
}
