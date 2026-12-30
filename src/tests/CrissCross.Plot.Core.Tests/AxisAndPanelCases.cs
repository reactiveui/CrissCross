// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.InteropServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks tick choosers, axes, panels, comparers and the helpers around them.</summary>
internal static class AxisAndPanelCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 30;

    /// <summary>The longest run of dates tried.</summary>
    internal const int Days = 500;

    /// <summary>The number base of a decade.</summary>
    internal const int Decade = 10;

    /// <summary>The day after which a Monday is marked.</summary>
    internal const int MiddleStart = 14;

    /// <summary>The day before which a Monday is marked.</summary>
    internal const int MiddleEnd = 27;

    /// <summary>The width of each drawing.</summary>
    internal const int Width = 400;

    /// <summary>The height of each drawing.</summary>
    internal const int Height = 300;

    /// <summary>Halves a length.</summary>
    internal const double Half = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Checks two tick lists are the same.</summary>
    /// <param name="actual">The ticks found.</param>
    /// <param name="expected">The ticks expected.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Same(List<FinancialTick> actual, List<FinancialTick> expected) =>
        actual.Count == expected.Count && CollectionsMarshal.AsSpan(actual).SequenceEqual(CollectionsMarshal.AsSpan(expected));

    /// <summary>Lists the first day of each new month.</summary>
    /// <param name="dates">The dates.</param>
    /// <param name="first">The first index in view.</param>
    /// <param name="last">The last index in view.</param>
    /// <returns>The marks, with January written as its year.</returns>
    internal static List<FinancialTick> MonthStarts(DateTime[] dates, int first, int last)
    {
        List<FinancialTick> ticks = [];
        var month = dates[0].Month;
        for (var i = first; i <= last; i++)
        {
            if (dates[i].Month == month)
            {
                continue;
            }

            month = dates[i].Month;
            ticks.Add(new(i, month == 1 ? dates[i].Year.ToString(CultureInfo.CurrentCulture) : DateLabels.FormatGregorianPeriod(new(dates[i], TimeSpan.Zero), "MMM")));
        }

        return ticks;
    }

    /// <summary>Lists the first day of each new month, and the Mondays in the middle of a month.</summary>
    /// <param name="dates">The dates.</param>
    /// <param name="first">The first index in view.</param>
    /// <param name="last">The last index in view.</param>
    /// <returns>The marks.</returns>
    internal static List<FinancialTick> MonthsWithMondays(DateTime[] dates, int first, int last)
    {
        List<FinancialTick> ticks = [];
        var month = dates[0].Month;
        for (var i = first; i <= last; i++)
        {
            var date = dates[i];
            if (date.Month != month)
            {
                month = date.Month;
                ticks.Add(new(i, DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "MMM")));
            }
            else if (date is { DayOfWeek: DayOfWeek.Monday, Day: > MiddleStart and < MiddleEnd })
            {
                ticks.Add(new(i, date.Day.ToString(CultureInfo.CurrentCulture)));
            }
        }

        return ticks;
    }

    /// <summary>Lists the first day of each new year.</summary>
    /// <param name="dates">The dates.</param>
    /// <param name="first">The first index in view.</param>
    /// <param name="last">The last index in view.</param>
    /// <returns>The marks.</returns>
    internal static List<FinancialTick> YearStarts(DateTime[] dates, int first, int last)
    {
        List<FinancialTick> ticks = [];
        var year = dates[0].Year;
        for (var i = first; i <= last; i++)
        {
            if (dates[i].Year == year)
            {
                continue;
            }

            year = dates[i].Year;
            ticks.Add(new(i, year.ToString(CultureInfo.CurrentCulture)));
        }

        return ticks;
    }

    /// <summary>A panel on any edge, which draws nothing.</summary>
    internal sealed class EdgePanel : Panels.PanelBase
    {
        /// <inheritdoc/>
        public override float Measure(Paint paint) => 0;

        /// <inheritdoc/>
        public override void Render(RenderPack rp, float size, float offset)
        {
        }
    }
}
