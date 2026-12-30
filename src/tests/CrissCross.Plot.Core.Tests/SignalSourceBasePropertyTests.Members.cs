// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalSourceBase</c>.</summary>
public sealed partial class SignalSourceBasePropertyTests
{
    /// <summary>Checks a user's signal places samples by its period and offsets, keeps the drawn part inside the data, and scales its limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexPositionsAndLimits_FollowPeriodAndOffset()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Reach, Reach].Array[1, 9], Gen.Int[1, 8], Whole, Gen.Int[-Two, 10], Gen.Int[1, Four], Placed), static input =>
        {
            var values = Array.ConvertAll(input.Values, static v => (double)v);
            var period = input.Period / Quarters;
            var source = new SharedShortFormCases.ListedSignal(values) { Period = period, XOffset = input.Offset, YOffset = input.Offset, YScale = input.Scale };
            source.MinimumIndex = input.First;
            var first = Math.Max(0, input.First);
            var last = values.Length - 1;
            var right = source.MinRenderIndex == first && source.MaxRenderIndex == last && !source.UsePixelOverlap;
            for (var i = 0; right && i < values.Length; i++)
            {
                var x = source.GetX(i);
                right = Exactly.Same(x, (i * period) + input.Offset) && source.GetIndex(x + (period / Two), false) == i
                    && source.GetIndex(x + (period / Two), true) == Math.Min(Math.Max(i, first), last);
            }

            if (!right || first > last)
            {
                return right;
            }

            var low = double.MaxValue;
            var high = double.MinValue;
            for (var i = first; i <= last; i++)
            {
                low = Math.Min(low, values[i]);
                high = Math.Max(high, values[i]);
            }

            var across = source.GetLimitsX();
            var up = source.GetLimitsY();
            return Exactly.Same(across.Min, source.GetX(first)) && Exactly.Same(across.Max, source.GetX(last))
                && Exactly.Same(up.Min, (low * input.Scale) + input.Offset) && Exactly.Same(up.Max, (high * input.Scale) + input.Offset);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a placed signal from its parts.</summary>
    /// <param name="values">The samples.</param>
    /// <param name="period">The spacing.</param>
    /// <param name="offset">Both offsets.</param>
    /// <param name="first">The first sample asked for.</param>
    /// <param name="scale">The height scale.</param>
    /// <returns>The signal.</returns>
    private static SignalCase Placed(int[] values, int period, int offset, int first, int scale) => new(values, period, offset, first, scale);

    /// <summary>A signal and where it is placed.</summary>
    /// <param name="Values">The samples.</param>
    /// <param name="Period">The spacing in quarters.</param>
    /// <param name="Offset">Both offsets.</param>
    /// <param name="First">The first sample asked for.</param>
    /// <param name="Scale">The height scale.</param>
    private readonly record struct SignalCase(int[] Values, int Period, int Offset, int First, int Scale);
}
