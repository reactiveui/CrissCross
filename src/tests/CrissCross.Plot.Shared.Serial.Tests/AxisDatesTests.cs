// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how positions on a time axis are shown as text.</summary>
public sealed partial class AxisDatesTests
{
    /// <summary>Checks a crosshair follows the pointer past the last date without failing.</summary>
    /// <param name="hasDates">Whether the chart shows dates.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    [Arguments(true)]
    [Arguments(false)]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Crosshair_FollowsThePointerAnywhere(bool hasDates)
    {
        const double PastTheLastDate = 3_000_000;
        using var pointer = new Signal<Coordinates>();
        using var crosshair = new Crosshair_UI(new(), new CrosshairTarget("Pointer", 0), "Blue", new CrosshairUIOptions(hasDates, false, false, pointer, TimeProvider.System));
        pointer.OnNext(new(PastTheLastDate, 1));
        var past = crosshair.ChartSettings.MarkerText!.LabelText;
        pointer.OnNext(new(1, 1));
        var labels = new PastAndLabelText(past, crosshair.ChartSettings.MarkerText!.LabelText);

        var number = PastTheLastDate.ToString(hasDates ? "F2" : "0.##", CultureInfo.CurrentCulture);
        var first = hasDates ? DateLabels.Format(new(DateTime.FromOADate(1), TimeSpan.Zero), TimeFormat) : "1";
        await Assert.That(labels).IsEqualTo(new($"1\n{number}", $"1\n{first}"));
    }
}
