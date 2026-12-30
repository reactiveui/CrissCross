// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using PlotFigure = CrissCross.Plot.Reporting.PlotFigure;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>PlotFigure</c>.</summary>
public sealed class PlotFigurePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PlotFigure>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PlotFigure</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PlotFigure o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PlotFigure.Title", values.Text, x => Deprecated.SetPlotFigureTitle(o, x), () => o.Title);
        Expect(problems, "PlotFigure.Description", values.Text, x => Deprecated.SetPlotFigureDescription(o, x), () => o.Description);
    }
}
