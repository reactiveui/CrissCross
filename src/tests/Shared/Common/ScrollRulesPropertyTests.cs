// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ScrollRules"/>.</summary>
public sealed class ScrollRulesPropertyTests
{
    /// <summary>The height that can be scrolled.</summary>
    private const double Scrollable = 100D;

    /// <summary>A viewer inside its range that can scroll keeps the wheel.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task PassesWheelToParentNeverInsideTheRange() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, 99], Gen.Int[-3, 3], Gen.Bool, Drawn.Of).Sample(static (offset, delta, spill) =>
            !ScrollRules.PassesWheelToParent(false, Scrollable, offset, delta, spill))).ThrowsNothing();
}
