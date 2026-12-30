// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using EmptyTickGenerator = CrissCross.Plot.TickGenerators.EmptyTickGenerator;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>EmptyTickGenerator</c>.</summary>
public sealed class EmptyTickGeneratorPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<EmptyTickGenerator>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks every tick maker keeps its ticks inside what it was asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TickMakers_StayInRange()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(Gen.Int[SharedLibraryContractCases.Half, SharedLibraryContractCases.Most], Gen.Int[1, SharedLibraryContractCases.Most], Drawn.Of),
            static input =>
        {
            var (span, minors) = input;
            using var paint = Paint.NewDisposablePaint();
            LabelStyle labels = new();
            CoordinateRange range = new(0, span);
            var dates = SharedLibraryContractCases.Days();

            DecimalTickSpacingCalculator spacing = new();
            EvenlySpacedMinorTickGenerator between = new(minors);
            NumericAutomatic automatic = new() { TickSpacingCalculator = spacing, LabelFormatter = static value => $"v{value}", MinorTickGenerator = between };
            FinancialTickGenerator financial = new(dates) { MaxTickCount = SharedLibraryContractCases.Most };
            ITickGenerator[] makers = [automatic, financial, new EmptyTickGenerator(), new NumericFixedInterval()];
            var ok = true;
            foreach (var maker in makers)
            {
                maker.MaxTickCount = SharedLibraryContractCases.Most;
                maker.Regenerate(range, Edge.Bottom, new(SharedLibraryContractCases.Side * SharedLibraryContractCases.Most), paint, labels);
                ok &= maker.MaxTickCount == SharedLibraryContractCases.Most && maker.Ticks.Length <= SharedLibraryContractCases.Most * (minors + 1);
            }

            financial.Regenerate(range, Edge.Bottom, new(SharedLibraryContractCases.Side), paint, labels);
            EmptyTickGenerator empty = new();
            empty.Regenerate(range, Edge.Bottom, new(SharedLibraryContractCases.Side), paint, labels);
            ok &= empty.Ticks.Length == 0 && automatic.LabelFormatter(1) == "v1" && automatic.TickSpacingCalculator is DecimalTickSpacingCalculator;

            EvenlySpacedMinorTickGenerator even = new(1) { MinorTicksPerMajorTick = minors };
            foreach (var minor in new IMinorTickGenerator[] { even, automatic.MinorTickGenerator })
            {
                foreach (var position in minor.GetMinorTicks([0, span], range))
                {
                    ok &= position >= 0 && position <= span;
                }
            }

            foreach (var position in spacing.GenerateTickPositions(range, new(SharedLibraryContractCases.Side * SharedLibraryContractCases.Most), new(SharedLibraryContractCases.Side)))
            {
                ok &= position >= -SharedLibraryContractCases.Tolerance && position <= span + SharedLibraryContractCases.Tolerance;
            }

            return ok && even.MinorTicksPerMajorTick.CompareTo(minors) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>EmptyTickGenerator</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(EmptyTickGenerator o, in SettingValues values, List<string> problems) =>
        Expect(problems, "EmptyTickGenerator.MaxTickCount", values.Whole, x => o.MaxTickCount = x, () => o.MaxTickCount);
}
