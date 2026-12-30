// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using static CrissCross.Plot.Core.Tests.TickCases;
using LogMinorTickGenerator = CrissCross.Plot.TickGenerators.LogMinorTickGenerator;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>LogMinorTickGenerator</c>.</summary>
public sealed class LogMinorTickGeneratorPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LogMinorTickGenerator>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks logarithmic minor ticks sit at the logarithms between major ticks, a step beyond each end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LogMinorTicks_SitAtTheLogarithms()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[-TickCases.Most, TickCases.Most],
            Gen.Int[1, TickCases.Most],
            Gen.Int[0, TickCases.Most],
            Gen.Int[1, TickCases.Ten],
            Gen.Int[0, TickCases.Most * TickCases.Most * TickCases.Ten],
            Drawn.Of),
            static input =>
        {
            var (first, step, more, divisions, limit) = input;
            var majors = TickCases.Steps(first, step, more);
            LogMinorTickGenerator generator = new() { Divisions = divisions, ResourceLimits = PlotResourceLimits.Default with { MaximumMinorTicks = limit + 1 } };
            List<double> expected = [];
            var wanted = (more + TickCases.Margin) * (divisions - 1);
            for (var major = -1; majors.Length >= 2 && wanted <= limit + 1 && major <= majors.Length; major++)
            {
                for (var part = 1; part < divisions; part++)
                {
                    expected.Add(first + (major * step) + (step * Math.Log10((double)part * TickCases.Ten / divisions)));
                }
            }

            return Match([.. generator.GetMinorTicks(majors, new(first, first + step))], expected, TickCases.Close);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>LogMinorTickGenerator</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(LogMinorTickGenerator o, in SettingValues values, List<string> problems) =>
        Expect(problems, "LogMinorTickGenerator.Divisions", values.Whole, x => o.Divisions = x, () => o.Divisions);
}
