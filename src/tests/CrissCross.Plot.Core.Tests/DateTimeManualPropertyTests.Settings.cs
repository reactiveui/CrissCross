// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using DateTimeManual = CrissCross.Plot.TickGenerators.DateTimeManual;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>DateTimeManual</c>.</summary>
public sealed partial class DateTimeManualPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DateTimeManual>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a date axis takes hand placed dates and converts dates with them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateAxis_TakesHandPlacedDates()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, ReportedFaultCases.Size].Array[1, ReportedFaultCases.Maximum], static days =>
        {
            var dates = Array.ConvertAll(days, static day => DateTime.FromOADate(day));
            var generator = new DateTimeManual();
            foreach (var date in dates)
            {
                generator.AddMajor(date, "day");
            }

            var axis = new DateTimeXAxis { TickGenerator = (ITickGenerator)generator };
            double[] converted = [.. axis.ConvertToCoordinateSpace(dates)];
            using var paint = Paint.NewDisposablePaint();
            axis.TickGenerator.Regenerate(new(0, ReportedFaultCases.Size), Edge.Bottom, new(ReportedFaultCases.Size), paint, new());
            return axis.TickGenerator.Ticks.Length == dates.Length
                && converted.Length == days.Length
                && Exactly.Same(converted[0], days[0]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>DateTimeManual</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(DateTimeManual o, in SettingValues values, List<string> problems) =>
        Expect(problems, "DateTimeManual.MaxTickCount", values.Whole, x => o.MaxTickCount = x, () => o.MaxTickCount);
}
