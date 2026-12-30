// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using SignalXYSourceDoubleArray = CrissCross.Plot.DataSources.SignalXYSourceDoubleArray;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>SignalXYSourceDoubleArray</c>.</summary>
public sealed partial class SignalXYSourceDoubleArrayPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<SignalXYSourceDoubleArray>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>SignalXYSourceDoubleArray</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(SignalXYSourceDoubleArray o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "SignalXYSourceDoubleArray.Rotated", values.Flag, x => o.Rotated = x, () => o.Rotated);
        Expect(problems, "SignalXYSourceDoubleArray.XOffset", AsNumber(values), x => o.XOffset = x, () => o.XOffset);
        Expect(problems, "SignalXYSourceDoubleArray.YOffset", AsNumber(values), x => o.YOffset = x, () => o.YOffset);
        Expect(problems, "SignalXYSourceDoubleArray.YScale", AsNumber(values), x => o.YScale = x, () => o.YScale);
        Expect(problems, "SignalXYSourceDoubleArray.XScale", AsNumber(values), x => o.XScale = x, () => o.XScale);
        Expect(problems, "SignalXYSourceDoubleArray.MinimumIndex", values.Whole, x => o.MinimumIndex = x, () => o.MinimumIndex);
        Expect(problems, "SignalXYSourceDoubleArray.MaximumIndex", values.Whole, x => o.MaximumIndex = x, () => o.MaximumIndex);
    }
}
