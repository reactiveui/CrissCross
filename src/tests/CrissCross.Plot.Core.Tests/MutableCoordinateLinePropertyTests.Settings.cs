// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MutableCoordinateLine</c>.</summary>
public sealed partial class MutableCoordinateLinePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MutableCoordinateLine>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MutableCoordinateLine</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MutableCoordinateLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MutableCoordinateLine.X1", AsNumber(values), x => o.X1 = x, () => o.X1);
        Expect(problems, "MutableCoordinateLine.X2", AsNumber(values), x => o.X2 = x, () => o.X2);
        Expect(problems, "MutableCoordinateLine.Y1", AsNumber(values), x => o.Y1 = x, () => o.Y1);
        Expect(problems, "MutableCoordinateLine.Y2", AsNumber(values), x => o.Y2 = x, () => o.Y2);
    }
}
