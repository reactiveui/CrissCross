// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using ColorBar = CrissCross.Plot.Panels.ColorBar;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>ColorBar</c>.</summary>
public sealed partial class ColorBarPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ColorBar>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>ColorBar</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ColorBar o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ColorBar.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "ColorBar.Edge", Member<Edge>(values), x => o.Edge = x, () => o.Edge);
        Expect(problems, "ColorBar.Width", AsSingle(values), x => o.Width = x, () => o.Width);
        Expect(problems, "ColorBar.Label", values.Text, x => o.Label = x, () => o.Label);
        Expect(problems, "ColorBar.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "ColorBar.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "ColorBar.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
    }
}
