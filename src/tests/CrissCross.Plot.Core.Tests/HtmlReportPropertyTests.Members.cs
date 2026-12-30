// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>HtmlReport</c>.</summary>
public sealed partial class HtmlReportPropertyTests
{
    /// <summary>Checks each added plot is listed with its title and description, in the order added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Figures_ListTheAddedPlotsInOrder()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.String[Gen.Char['a', 'z'], 1, 6].Array[1, 4], static input =>
        {
            var report = new CrissCross.Plot.Reporting.HtmlReport();
            using var plot = new Plot();
            foreach (var title in input)
            {
                report.Add(plot, title, title);
            }

            var right = report.Figures.Count == input.Length;
            var html = report.GetHtml();
            for (var i = 0; right && i < input.Length; i++)
            {
                right = report.Figures[i].Title == input[i] && report.Figures[i].Description == input[i] && ReferenceEquals(report.Figures[i].Plot, plot)
                    && html.Contains($"<p>{input[i]}</p>", StringComparison.Ordinal);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
