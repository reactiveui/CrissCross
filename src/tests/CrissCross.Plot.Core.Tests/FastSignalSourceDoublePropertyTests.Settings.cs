// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using FastSignalSourceDouble = CrissCross.Plot.DataSources.FastSignalSourceDouble;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>FastSignalSourceDouble</c>.</summary>
public sealed partial class FastSignalSourceDoublePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FastSignalSourceDouble>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FastSignalSourceDouble</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(FastSignalSourceDouble o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "FastSignalSourceDouble.Period", AsNumber(values), x => o.Period = x, () => o.Period);
        Expect(problems, "FastSignalSourceDouble.MinimumIndex", values.Whole, x => o.MinimumIndex = x, () => o.MinimumIndex);
        Expect(problems, "FastSignalSourceDouble.MaximumIndex", values.Whole, x => o.MaximumIndex = x, () => o.MaximumIndex);
        Expect(problems, "FastSignalSourceDouble.XOffset", AsNumber(values), x => o.XOffset = x, () => o.XOffset);
        Expect(problems, "FastSignalSourceDouble.YOffset", AsNumber(values), x => o.YOffset = x, () => o.YOffset);
        Expect(problems, "FastSignalSourceDouble.YScale", AsNumber(values), x => o.YScale = x, () => o.YScale);
    }
}
