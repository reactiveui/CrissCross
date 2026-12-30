// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>Checks the scale precision is kept, and a dial with no radius still draws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Cultures]
    public async Task ScaleValuePrecision_IsKept() =>
        await Assert.That(static () => Gen.Int[1, Registration.Samples].Sample(
            static precision =>
            {
                CircularGauge gauge = new() { ScaleValuePrecision = precision, Radius = 0 };
                using ControlHost host = new(gauge);
                gauge.Value = precision;
                return gauge.ScaleValuePrecision == precision;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
