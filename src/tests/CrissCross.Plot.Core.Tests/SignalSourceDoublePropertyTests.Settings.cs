// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using SignalSourceDouble = CrissCross.Plot.DataSources.SignalSourceDouble;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>SignalSourceDouble</c>.</summary>
public sealed partial class SignalSourceDoublePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<SignalSourceDouble>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>SignalSourceDouble</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(SignalSourceDouble o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "SignalSourceDouble.Period", AsNumber(values), x => o.Period = x, () => o.Period);
        Expect(problems, "SignalSourceDouble.MinimumIndex", values.Whole, x => o.MinimumIndex = x, () => o.MinimumIndex);
        Expect(problems, "SignalSourceDouble.MaximumIndex", values.Whole, x => o.MaximumIndex = x, () => o.MaximumIndex);
        Expect(problems, "SignalSourceDouble.XOffset", AsNumber(values), x => o.XOffset = x, () => o.XOffset);
        Expect(problems, "SignalSourceDouble.YOffset", AsNumber(values), x => o.YOffset = x, () => o.YOffset);
        Expect(problems, "SignalSourceDouble.YScale", AsNumber(values), x => o.YScale = x, () => o.YScale);
    }
}
