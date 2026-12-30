// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using NumericManual = CrissCross.Plot.TickGenerators.NumericManual;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>NumericManual</c>.</summary>
public sealed partial class NumericManualPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<NumericManual>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks hand placed ticks keep their positions, and need a label for each.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManualTicks_KeepTheirPositions()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-LimitsAndControlCases.Maximum, LimitsAndControlCases.Maximum], static position =>
        {
            var ticks = new NumericManual([Tick.Major(position, "major")]);
            ticks.AddMinor(position + 1);
            using var paint = Paint.NewDisposablePaint();
            ticks.Regenerate(new(position, position + 1), Edge.Bottom, new(LimitsAndControlCases.Maximum), paint, new());
            return ticks.Ticks.Length == 2 && ticks.Ticks[0].IsMajor && !ticks.Ticks[1].IsMajor;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new NumericManual([1D], [])).Throws<ArgumentException>();
    }

    /// <summary>Sets every setting of <c>NumericManual</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(NumericManual o, in SettingValues values, List<string> problems) =>
        Expect(problems, "NumericManual.MaxTickCount", values.Whole, x => o.MaxTickCount = x, () => o.MaxTickCount);
}
