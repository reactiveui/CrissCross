// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the live chart over generated input.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>Checks a date axis is used exactly when the sources declare one date kind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UsesDateAxis_NeedsOneDateKind()
    {
        var kind = Gen.Enum<PlotXAxisKind>().Select(static value => (PlotXAxisKind?)value);
        Gen.OneOf(Gen.Const((PlotXAxisKind?)null), kind).Array[0, Most].Sample(static kinds =>
        {
            var sources = new IReactivePlotSource[kinds.Length];
            HashSet<PlotXAxisKind> declared = [];
            for (var i = 0; i < kinds.Length; i++)
            {
                sources[i] = ReactivePlotSource.FromUpdates(new("a", 0), PlotType.Line, Observable.Empty<ReactivePlotUpdate>(), kinds[i]);
                if (kinds[i] is { } axisKind)
                {
                    _ = declared.Add(axisKind);
                }
            }

            var expected = declared.Count == 1 && (declared.Contains(PlotXAxisKind.OADate) || declared.Contains(PlotXAxisKind.Ticks));
            return ChartPointerRules.UsesDateAxis(sources) == expected;
        });
        await Assert.That(ChartPointerRules.UsesDateAxis([])).IsFalse();
    }
}
