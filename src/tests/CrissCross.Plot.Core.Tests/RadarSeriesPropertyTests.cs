// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="RadarSeries"/>.</summary>
public sealed partial class RadarSeriesPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new RadarSeries(),
                SettingCheck.Of<RadarSeries, string>(
                    nameof(RadarSeries.LegendText),
                    Gen.String,
                    static (owner, value) => owner.LegendText = value,
                    static owner => owner.LegendText)) > 0).IsTrue();
}
