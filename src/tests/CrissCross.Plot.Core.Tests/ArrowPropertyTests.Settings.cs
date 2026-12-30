// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Arrow = CrissCross.Plot.Plottables.Arrow;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Arrow</c>.</summary>
public sealed partial class ArrowPropertyTests
{
    /// <summary>Sets every setting of <c>Arrow</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Arrow o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Arrow.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Arrow.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Arrow.ArrowLineColor", Tint(values), x => o.ArrowLineColor = x, () => o.ArrowLineColor);
        Expect(problems, "Arrow.ArrowLineWidth", AsSingle(values), x => o.ArrowLineWidth = x, () => o.ArrowLineWidth);
        Expect(problems, "Arrow.ArrowFillColor", Tint(values), x => o.ArrowFillColor = x, () => o.ArrowFillColor);
        Expect(problems, "Arrow.ArrowMinimumLength", AsSingle(values), x => o.ArrowMinimumLength = x, () => o.ArrowMinimumLength);
        Expect(problems, "Arrow.ArrowMaximumLength", AsSingle(values), x => o.ArrowMaximumLength = x, () => o.ArrowMaximumLength);
        Expect(problems, "Arrow.ArrowOffset", AsSingle(values), x => o.ArrowOffset = x, () => o.ArrowOffset);
        Expect(problems, "Arrow.ArrowAnchor", Member<ArrowAnchor>(values), x => o.ArrowAnchor = x, () => o.ArrowAnchor);
        Expect(problems, "Arrow.ArrowWidth", AsSingle(values), x => o.ArrowWidth = x, () => o.ArrowWidth);
        Expect(problems, "Arrow.ArrowheadAxisLength", AsSingle(values), x => o.ArrowheadAxisLength = x, () => o.ArrowheadAxisLength);
        Expect(problems, "Arrow.ArrowheadLength", AsSingle(values), x => o.ArrowheadLength = x, () => o.ArrowheadLength);
        Expect(problems, "Arrow.ArrowheadWidth", AsSingle(values), x => o.ArrowheadWidth = x, () => o.ArrowheadWidth);
    }
}
