// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using FractionalAutoScaler = CrissCross.Plot.AutoScalers.FractionalAutoScaler;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>FractionalAutoScaler</c>.</summary>
public sealed partial class FractionalAutoScalerPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FractionalAutoScaler>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FractionalAutoScaler</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(FractionalAutoScaler o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "FractionalAutoScaler.InvertedX", values.Flag, x => o.InvertedX = x, () => o.InvertedX);
        Expect(problems, "FractionalAutoScaler.InvertedY", values.Flag, x => o.InvertedY = x, () => o.InvertedY);
    }
}
