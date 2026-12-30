// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using EvenlySpacedMinorTickGenerator = CrissCross.Plot.TickGenerators.EvenlySpacedMinorTickGenerator;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>EvenlySpacedMinorTickGenerator</c>.</summary>
public sealed class EvenlySpacedMinorTickGeneratorPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<EvenlySpacedMinorTickGenerator>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks tick spacing for short lists, small labels and a wanted number of ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TickSpacing_HandlesItsEdges()
    {
        var checks = PropertyCheck.Holds(Gen.Int[EdgeCases.Half, EdgeCases.Most], static size =>
        {
            using var paint = Paint.NewDisposablePaint();
            EvenlySpacedMinorTickGenerator even = new(size);
            var none = 0;
            foreach (var unused in even.GetMinorTicks([1], new(0, size)))
            {
                none++;
            }

            NumericAutomatic wanted = new() { TargetTickCount = size };
            wanted.Regenerate(new(0, size), Edge.Bottom, new(EdgeCases.Side * EdgeCases.Most), paint, new());
            DecimalTickSpacingCalculator spacing = new();
            var narrow = spacing.GenerateTickPositions(new(0, size), new(EdgeCases.Side * EdgeCases.Most), new(1));
            return none == 0 && wanted.Ticks.Length > 0 && narrow.Length > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>EvenlySpacedMinorTickGenerator</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(EvenlySpacedMinorTickGenerator o, in SettingValues values, List<string> problems) =>
        Expect(problems, "EvenlySpacedMinorTickGenerator.MinorTicksPerMajorTick", AsNumber(values), x => o.MinorTicksPerMajorTick = x, () => o.MinorTicksPerMajorTick);
}
