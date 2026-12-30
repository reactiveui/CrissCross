// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using HtmlReport = CrissCross.Plot.Reporting.HtmlReport;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>HtmlReport</c>.</summary>
public sealed partial class HtmlReportPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<HtmlReport>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>HtmlReport</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(HtmlReport o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "HtmlReport.Title", values.Text, x => o.Title = x, () => o.Title);
        Expect(problems, "HtmlReport.Description", values.Text, x => o.Description = x, () => o.Description);
        Expect(problems, "HtmlReport.DefaultPlotWidth", values.Whole, x => o.DefaultPlotWidth = x, () => o.DefaultPlotWidth);
        Expect(problems, "HtmlReport.DefaultPlotHeight", values.Whole, x => o.DefaultPlotHeight = x, () => o.DefaultPlotHeight);
        Expect(problems, "HtmlReport.Template", values.Text, x => o.Template = x, () => o.Template);
    }
}
