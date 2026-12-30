// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ControlDefaults"/>.</summary>
public sealed class ControlDefaultsTests
{
    /// <summary>The gauge parts lie inside the dial and in order.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task GaugeLengthsLieInsideTheDial()
    {
        double[] lengths =
        [
            ControlDefaults.GaugePointerLength,
            ControlDefaults.GaugeScaleLabelRadius,
            ControlDefaults.GaugeScaleRadius,
            ControlDefaults.GaugeRadius,
        ];

        await Assert.That(lengths).IsInOrder();
    }

    /// <summary>A date picker offers every later date until another end is set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task DisplayDateEnd_IsTheLastDate() =>
        await Assert.That(ControlDefaults.DisplayDateEnd == DateTimeOffset.MaxValue).IsTrue();
}
