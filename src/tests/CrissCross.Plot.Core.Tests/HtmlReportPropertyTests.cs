// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.Reporting;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SharedUtilityMemberCases;
using HtmlReport = CrissCross.Plot.Reporting.HtmlReport;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="HtmlReport"/>.</summary>
public sealed partial class HtmlReportPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new HtmlReport(),
                SettingCheck.Of<HtmlReport, string>(nameof(HtmlReport.Title), Gen.String, static (owner, value) => owner.Title = value, static owner => owner.Title),
                SettingCheck.Of<HtmlReport, string>(nameof(HtmlReport.Description), Gen.String, static (owner, value) => owner.Description = value, static owner => owner.Description),
                SettingCheck.Of<HtmlReport, int>(
                    nameof(HtmlReport.DefaultPlotWidth),
                    ValidValues.Whole,
                    static (owner, value) => owner.DefaultPlotWidth = value,
                    static owner => owner.DefaultPlotWidth),
                SettingCheck.Of<HtmlReport, int>(
                    nameof(HtmlReport.DefaultPlotHeight),
                    ValidValues.Whole,
                    static (owner, value) => owner.DefaultPlotHeight = value,
                    static owner => owner.DefaultPlotHeight),
                SettingCheck.Of<HtmlReport, string>(nameof(HtmlReport.Template), Gen.String, static (owner, value) => owner.Template = value, static owner => owner.Template)) > 0).IsTrue();

    /// <summary>Checks a report holds what is added to it and is saved as it reads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Report_HoldsWhatIsAdded()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedUtilityMemberCases.Most], static number =>
        {
            using var plot = new Plot();
            var report = new HtmlReport();
            var text = number.ToString(CultureInfo.InvariantCulture);
            report.Add(plot, $"added {text}");
            report.AddHeading($"heading <{text}", HeadingLevel);
            report.AddParagraph($"paragraph {text}");
            report.AddHtml($"<b>raw {text}</b>");
            report.AddPlotPng(plot, $"png {text}", "one");
            report.AddPlotPng(plot, $"small {text}", "two", SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side);
            report.AddPlotSvg(plot, $"svg {text}", "three");
            report.AddPlotSvg(plot, $"little {text}", "four", SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side);
            report.AddPageBreak();
            var html = report.GetHtml();
            string[] wanted = [$"added {text}", $"heading &lt;{text}", $"paragraph {text}", $"<b>raw {text}", $"png {text}", $"small {text}", $"svg {text}", $"little {text}", "<hr "];
            var all = true;
            foreach (var part in wanted)
            {
                all &= SharedUtilityMemberCases.Holds(html, part);
            }

            return all;
        });
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.html");
        var saved = new HtmlReport();
        saved.SaveAs(path);
        var written = await File.ReadAllTextAsync(path);
        File.Delete(path);

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(written).IsEqualTo(saved.GetHtml());
    }
}
