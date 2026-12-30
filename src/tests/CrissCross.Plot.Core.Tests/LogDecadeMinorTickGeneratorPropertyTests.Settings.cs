// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using static CrissCross.Plot.Core.Tests.TickCases;
using LogDecadeMinorTickGenerator = CrissCross.Plot.TickGenerators.LogDecadeMinorTickGenerator;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>LogDecadeMinorTickGenerator</c>.</summary>
public sealed class LogDecadeMinorTickGeneratorPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LogDecadeMinorTickGenerator>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks decade minor ticks cover every decade in view, unless there would be too many.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DecadeMinorTicks_CoverEveryDecadeInView()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[-TickCases.Most, TickCases.Most],
            Gen.Int[0, TickCases.Most],
            Gen.Int[1, TickCases.Most],
            Gen.Int[0, TickCases.Most * TickCases.Most * TickCases.Ten],
            Gen.Bool,
            Drawn.Of),
            static input =>
        {
            var (low, span, perDecade, limit, partial) = input;
            var edge = partial ? PartOfADecade : 0;
            CoordinateRange view = new(low + edge, low + span - edge);
            LogDecadeMinorTickGenerator generator = new() { TicksPerDecade = perDecade, ResourceLimits = PlotResourceLimits.Default with { MaximumMinorTicks = limit + 1 } };
            var from = Math.Floor(view.Min);
            var to = Math.Ceiling(view.Max);
            var decades = (int)(to - from) + 1;
            List<double> expected = [];
            for (var decade = 0; from < to && (long)decades * (perDecade - 1) <= limit + 1 && decade < decades; decade++)
            {
                for (var part = 1; part < perDecade; part++)
                {
                    expected.Add(from + decade + Math.Log10((double)part * TickCases.Ten / perDecade));
                }
            }

            return Match([.. generator.GetMinorTicks([], view)], expected, TickCases.Close);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>LogDecadeMinorTickGenerator</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(LogDecadeMinorTickGenerator o, in SettingValues values, List<string> problems) =>
        Expect(problems, "LogDecadeMinorTickGenerator.TicksPerDecade", values.Whole, x => o.TicksPerDecade = x, () => o.TicksPerDecade);
}
