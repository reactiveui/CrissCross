// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using TitlePanel = CrissCross.Plot.Panels.TitlePanel;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>TitlePanel</c>.</summary>
public sealed partial class TitlePanelPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<TitlePanel>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>TitlePanel</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(TitlePanel o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "TitlePanel.VerticalPadding", AsSingle(values), x => o.VerticalPadding = x, () => o.VerticalPadding);
        Expect(problems, "TitlePanel.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "TitlePanel.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "TitlePanel.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "TitlePanel.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
        Expect(problems, "TitlePanel.FullFigureCenter", values.Flag, x => o.FullFigureCenter = x, () => o.FullFigureCenter);
    }
}
