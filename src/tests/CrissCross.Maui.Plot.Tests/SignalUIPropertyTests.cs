// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="SignalUI"/>.</summary>
public sealed partial class SignalUIPropertyTests
{
    /// <summary>Checks ticks become dates on the axis, and other values are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateTimeValues_ConvertsOnlyTicks()
    {
        var values = Gen.Long[Start.AddYears(-Days).Ticks, Start.AddYears(Days).Ticks].Select(static ticks => (double)ticks).Array[0, 6];

        values.Sample(static source =>
        {
            var dates = SignalUI.CreateTimeValues(source, true);
            var numbers = SignalUI.CreateTimeValues(source, false);
            return PlotGenerators.Matches(numbers, source)
                && PlotGenerators.Matches(dates, Array.ConvertAll(source, static ticks => new DateTime(Convert.ToInt64(ticks), DateTimeKind.Local).ToOADate()));
        });

        await Assert.That(double.IsNaN(SignalUI.CreateTimeValues([-1], true)[0])).IsTrue();
    }
}
