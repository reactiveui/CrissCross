// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the offsets asked for.</summary>
public sealed class PassiveScrollingPropertyTests
{
    /// <summary>The difference two sizes may have.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>An offset is never before the start.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClampOffset_IsNeverNegative() =>
        await Assert.That(static () => Gen.Double.Sample(static value =>
            PassiveScrolling.ClampOffset(value) is { } clamped && clamped >= 0D && (value <= 0D || double.IsNaN(value) || Math.Abs(clamped - value) <= Tolerance * Math.Abs(value)))).ThrowsNothing();
}
