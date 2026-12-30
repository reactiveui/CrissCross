// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using InteractiveMarker = CrissCross.Plot.Plottables.Interactive.InteractiveMarker;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>InteractiveMarker</c>.</summary>
public sealed partial class InteractiveMarkerPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<InteractiveMarker>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>InteractiveMarker</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(InteractiveMarker o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "InteractiveMarker.X", AsNumber(values), x => o.X = x, () => o.X);
        Expect(problems, "InteractiveMarker.Y", AsNumber(values), x => o.Y = x, () => o.Y);
        Expect(problems, "InteractiveMarker.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "InteractiveMarker.Cursor", Member<Cursor>(values), x => o.Cursor = x, () => o.Cursor);
    }
}
