// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive;
#endif

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ProcessValueSnapshots"/>.</summary>
public sealed class ProcessValueSnapshotsTests
{
    /// <summary>The top of the default range.</summary>
    private const double FullScale = 100D;

    /// <summary>An indicator with nothing to show says its quality is bad over a range of one hundred.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Empty_HasNoValue()
    {
        var empty = ProcessValueSnapshots.Empty;

        await Assert.That(empty.Label).IsEqualTo("Process value");
        await Assert.That(empty.HasValidValue).IsFalse();
        await Assert.That(empty.Status).IsEqualTo(ProcessValueStatus.BadQuality);
        await Assert.That(empty.Maximum).IsEqualTo(FullScale);
    }
}
