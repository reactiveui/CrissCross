// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Phasor = CrissCross.Plot.Plottables.Phasor;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Phasor</c>.</summary>
public sealed partial class PhasorPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Phasor>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Phasor</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Phasor o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Phasor.PaddingFraction", AsNumber(values), x => o.PaddingFraction = x, () => o.PaddingFraction);
        Expect(problems, "Phasor.PaddingArc", AsNumber(values), x => o.PaddingArc = x, () => o.PaddingArc);
        Expect(problems, "Phasor.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Phasor.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Phasor.ArrowLineColor", Tint(values), x => o.ArrowLineColor = x, () => o.ArrowLineColor);
        Expect(problems, "Phasor.ArrowLineWidth", AsSingle(values), x => o.ArrowLineWidth = x, () => o.ArrowLineWidth);
        Expect(problems, "Phasor.ArrowFillColor", Tint(values), x => o.ArrowFillColor = x, () => o.ArrowFillColor);
        Expect(problems, "Phasor.ArrowMinimumLength", AsSingle(values), x => o.ArrowMinimumLength = x, () => o.ArrowMinimumLength);
        Expect(problems, "Phasor.ArrowMaximumLength", AsSingle(values), x => o.ArrowMaximumLength = x, () => o.ArrowMaximumLength);
        Expect(problems, "Phasor.ArrowOffset", AsSingle(values), x => o.ArrowOffset = x, () => o.ArrowOffset);
        Expect(problems, "Phasor.ArrowAnchor", Member<ArrowAnchor>(values), x => o.ArrowAnchor = x, () => o.ArrowAnchor);
        Expect(problems, "Phasor.ArrowWidth", AsSingle(values), x => o.ArrowWidth = x, () => o.ArrowWidth);
        Expect(problems, "Phasor.ArrowheadAxisLength", AsSingle(values), x => o.ArrowheadAxisLength = x, () => o.ArrowheadAxisLength);
        Expect(problems, "Phasor.ArrowheadLength", AsSingle(values), x => o.ArrowheadLength = x, () => o.ArrowheadLength);
        Expect(problems, "Phasor.ArrowheadWidth", AsSingle(values), x => o.ArrowheadWidth = x, () => o.ArrowheadWidth);
    }
}
