// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Bracket = CrissCross.Plot.Plottables.Bracket;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Bracket</c>.</summary>
public sealed partial class BracketPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Bracket>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Bracket</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Bracket o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Bracket.EdgeLength", AsSingle(values), x => o.EdgeLength = x, () => o.EdgeLength);
        Expect(problems, "Bracket.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Bracket.LabelCounterClockwise", values.Flag, x => o.LabelCounterClockwise = x, () => o.LabelCounterClockwise);
        Expect(problems, "Bracket.Text", values.Text, x => o.Text = x, () => o.Text);
    }
}
