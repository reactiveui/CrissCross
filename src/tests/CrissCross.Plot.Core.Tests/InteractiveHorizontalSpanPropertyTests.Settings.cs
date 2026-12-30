// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using InteractiveHorizontalSpan = CrissCross.Plot.Plottables.Interactive.InteractiveHorizontalSpan;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>InteractiveHorizontalSpan</c>.</summary>
public sealed partial class InteractiveHorizontalSpanPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<InteractiveHorizontalSpan>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>InteractiveHorizontalSpan</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(InteractiveHorizontalSpan o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "InteractiveHorizontalSpan.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "InteractiveHorizontalSpan.EdgeCursor", Member<Cursor>(values), x => o.EdgeCursor = x, () => o.EdgeCursor);
        Expect(problems, "InteractiveHorizontalSpan.BodyCursor", Member<Cursor>(values), x => o.BodyCursor = x, () => o.BodyCursor);
        Expect(problems, "InteractiveHorizontalSpan.X1", AsNumber(values), x => o.X1 = x, () => o.X1);
        Expect(problems, "InteractiveHorizontalSpan.X2", AsNumber(values), x => o.X2 = x, () => o.X2);
    }
}
