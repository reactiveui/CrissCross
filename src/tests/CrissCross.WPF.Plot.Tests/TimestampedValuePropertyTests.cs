// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Plot;
#else
using CrissCross.WPF.Plot;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Properties of a timestamped value.</summary>
public sealed class TimestampedValuePropertyTests
{
    /// <summary>Equality depends on both the instant and the value, and the hash code agrees with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_TimestampAndValue_BothCount() => await Assert.That(static () =>
        Gen.Select(Gen.DateTimeOffset, Gen.Double, static (timestamp, value) => new TimestampedValue(timestamp, value))
            .Equality(static f => f
                .Compared(static (item, timestamp) => item with { Timestamp = timestamp }, Gen.DateTimeOffset)
                .Compared(static (item, value) => item with { Value = value }, Gen.Double))).ThrowsNothing();
}
