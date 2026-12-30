// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ScrollRules"/>.</summary>
public sealed class ScrollRulesTests
{
    /// <summary>Checks when the wheel is left to the parent.</summary>
    /// <param name="disabled">Whether scrolling is off.</param>
    /// <param name="height">The scrollable height.</param>
    /// <param name="offset">The scrolled distance.</param>
    /// <param name="delta">The wheel movement.</param>
    /// <param name="spill">Whether input passes on at an edge.</param>
    /// <param name="expected">Whether the parent gets it.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments(true, 10D, 5D, 1, false, true)]
    [Arguments(false, 0D, 0D, 1, false, true)]
    [Arguments(false, 10D, 0D, 1, true, true)]
    [Arguments(false, 10D, 10D, -1, true, true)]
    [Arguments(false, 10D, 0D, 1, false, false)]
    [Arguments(false, 10D, 0D, -1, true, false)]
    [Arguments(false, 10D, 10D, 1, true, false)]
    public async Task PassesWheelToParent_AtTheEdgesAndWhenNothingScrolls(bool disabled, double height, double offset, int delta, bool spill, bool expected) =>
        await Assert.That(ScrollRules.PassesWheelToParent(disabled, height, offset, delta, spill)).IsEqualTo(expected);
}
