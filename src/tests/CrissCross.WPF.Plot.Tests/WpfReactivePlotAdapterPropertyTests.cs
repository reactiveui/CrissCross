// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the value conversion of the reactive plot adapter over generated input.</summary>
public sealed class WpfReactivePlotAdapterPropertyTests
{
    /// <summary>The longest generated batch.</summary>
    private const int Longest = 8;

    /// <summary>Checks clock ticks become dates, ticks that cannot be shown become gaps and other values stay.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertXValues_ReadsTicksAsDates()
    {
        var ticks = Gen.OneOf(Gen.Long[0, DateTime.MaxValue.Ticks - TimeSpan.TicksPerDay].Select(static value => (double)value), Gen.Double.Special);
        ticks.Array[0, Longest].Sample(static values =>
        {
            var converted = WpfReactivePlotAdapter.ConvertXValues(values, PlotXAxisKind.Ticks);
            var kept = WpfReactivePlotAdapter.ConvertXValues(values, PlotXAxisKind.Numeric);
            var isSame = converted.Length == values.Length && kept.AsSpan().SequenceEqual(values);
            for (var i = 0; isSame && i < values.Length; i++)
            {
                isSame = converted[i].CompareTo(ClockTicks.ToAxisPosition(values[i])) == 0;
            }

            return isSame;
        });

        await Assert.That(WpfReactivePlotAdapter.ConvertXValues([-1], PlotXAxisKind.Ticks)[0]).IsNaN();
    }
}
