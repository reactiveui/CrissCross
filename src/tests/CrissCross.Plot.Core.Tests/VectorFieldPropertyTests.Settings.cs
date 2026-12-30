// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using VectorField = CrissCross.Plot.Plottables.VectorField;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>VectorField</c>.</summary>
public sealed partial class VectorFieldPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<VectorField>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>VectorField</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(VectorField o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "VectorField.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "VectorField.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "VectorField.ArrowLineColor", Tint(values), x => o.ArrowLineColor = x, () => o.ArrowLineColor);
        Expect(problems, "VectorField.ArrowLineWidth", AsSingle(values), x => o.ArrowLineWidth = x, () => o.ArrowLineWidth);
        Expect(problems, "VectorField.ArrowFillColor", Tint(values), x => o.ArrowFillColor = x, () => o.ArrowFillColor);
        Expect(problems, "VectorField.ArrowMinimumLength", AsSingle(values), x => o.ArrowMinimumLength = x, () => o.ArrowMinimumLength);
        Expect(problems, "VectorField.ArrowMaximumLength", AsSingle(values), x => o.ArrowMaximumLength = x, () => o.ArrowMaximumLength);
        Expect(problems, "VectorField.ArrowOffset", AsSingle(values), x => o.ArrowOffset = x, () => o.ArrowOffset);
        Expect(problems, "VectorField.ArrowAnchor", Member<ArrowAnchor>(values), x => o.ArrowAnchor = x, () => o.ArrowAnchor);
        Expect(problems, "VectorField.ArrowWidth", AsSingle(values), x => o.ArrowWidth = x, () => o.ArrowWidth);
        Expect(problems, "VectorField.ArrowheadAxisLength", AsSingle(values), x => o.ArrowheadAxisLength = x, () => o.ArrowheadAxisLength);
        Expect(problems, "VectorField.ArrowheadLength", AsSingle(values), x => o.ArrowheadLength = x, () => o.ArrowheadLength);
        Expect(problems, "VectorField.ArrowheadWidth", AsSingle(values), x => o.ArrowheadWidth = x, () => o.ArrowheadWidth);
        Expect(problems, "VectorField.MaximumArrowLength", AsSingle(values), x => o.MaximumArrowLength = x, () => o.MaximumArrowLength);
    }
}
