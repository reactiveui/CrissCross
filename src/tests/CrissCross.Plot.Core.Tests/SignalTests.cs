// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Signal</c>.</summary>
public sealed class SignalTests
{
    /// <summary>Checks a signal a user derives reads the samples it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedSignalSource_SeesItsSamples()
    {
        ExposedConstSignal signal = new(SharedShortFormCases.SampleValues);

        await Assert.That(signal.Length).IsEqualTo(SharedShortFormCases.SampleValues.Length);
        await Assert.That(signal.First).IsEqualTo(SharedShortFormCases.SampleValues[0]);
    }
}
