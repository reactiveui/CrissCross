// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using FinancialTickGenerator = CrissCross.Plot.TickGenerators.FinancialTickGenerator;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>FinancialTickGenerator</c>.</summary>
public sealed partial class FinancialTickGeneratorPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FinancialTickGenerator>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FinancialTickGenerator</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(FinancialTickGenerator o, in SettingValues values, List<string> problems) =>
        Expect(problems, "FinancialTickGenerator.MaxTickCount", values.Whole, x => o.MaxTickCount = x, () => o.MaxTickCount);
}
