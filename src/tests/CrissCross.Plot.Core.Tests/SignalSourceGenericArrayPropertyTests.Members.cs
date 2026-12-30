// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalSourceGenericArray</c>.</summary>
public sealed partial class SignalSourceGenericArrayPropertyTests
{
    /// <summary>Checks a span holds part of the signal exactly when one of its steps overlaps it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeContainsSignal_MeansSomeSampleIsInTheRange()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 9], Gen.Int[-Reach, Reach], Gen.Int[0, Reach], static (a, b, c) => new RangeCase(a, b / Quarters, c / Quarters)), static input =>
        {
            var source = new SignalSourceGenericArray<double>(new double[input.Length], 1);
            return source.RangeContainsSignal(input.From, input.From + input.Width) == (input.From + input.Width >= 0 && input.From < input.Length);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A signal length and a span across it.</summary>
    /// <param name="Length">The number of samples.</param>
    /// <param name="From">The start of the span.</param>
    /// <param name="Width">The width of the span.</param>
    private readonly record struct RangeCase(int Length, double From, double Width);
}
