// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests finding samples of a signal.</summary>
public sealed class SignalSourcesTests
{
    /// <summary>A position just before the first sample.</summary>
    private const double JustBefore = -0.5;

    /// <summary>Verifies a position just before the first sample is not sample nought.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetIndex_JustBeforeTheFirst_IsNegative() =>
        await Assert.That(SignalSources.GetIndex(JustBefore, 0, 1)).IsEqualTo(-1);

    /// <summary>Verifies a value that is not finite does not spoil the limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimits_SkipsValuesThatAreNotFinite()
    {
        var source = new SignalSourceDouble([1, double.NaN, double.PositiveInfinity, -1], 1);

        var limits = SignalSources.GetLimits(source);

        await Assert.That(limits).IsEqualTo(new(0, 1 + 1 + 1, -1, 1));
    }

    /// <summary>Checks a signal source finds whether its values reach a range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalSources_FindTheirRange()
    {
        SignalSourceGenericArray<double> array = new(SharedShortFormCases.SampleValues, 1);
        SignalSourceGenericList<double> list = new([.. SharedShortFormCases.SampleValues], 1);
        FastSignalSourceDouble fast = new(SharedShortFormCases.SampleValues, 1);
        SignalConstSource<double> constant = new(SharedShortFormCases.SampleValues, 1);
        ISampleRangeSource[] sources = [array, list, fast, constant];
        bool[] inside = [array.RangeContainsSignal(0, 1), list.RangeContainsSignal(0, 1), fast.RangeContainsSignal(0, 1), constant.RangeContainsSignal(0, 1)];
        bool[] outside = [array.RangeContainsSignal(Higher, SharedShortFormCases.Size), list.RangeContainsSignal(Higher, SharedShortFormCases.Size), fast.RangeContainsSignal(
            Higher,
            SharedShortFormCases.Size), constant.RangeContainsSignal(Higher, SharedShortFormCases.Size)];

        await Assert.That(sources.Length).IsEqualTo(SharedShortFormCases.Count);
        await Assert.That(inside.AsSpan().Contains(false)).IsFalse();
        await Assert.That(Array.TrueForAll(outside, static found => found == SignalSources.RangeContains(
            new SignalSourceGenericArray<double>(SharedShortFormCases.SampleValues, 1),
            Higher,
            SharedShortFormCases.Size))).IsTrue();
    }
}
