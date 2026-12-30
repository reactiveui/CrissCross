// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ThumbChoice"/>.</summary>
public sealed class ThumbChoiceTests
{
    /// <summary>Checks pressing a thumb chooses it, and pressing it again clears the choice.</summary>
    /// <param name="current">The rating before the press.</param>
    /// <param name="pressed">The thumb pressed.</param>
    /// <param name="expected">The rating after it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 1, 1)]
    [Arguments(1, 1, 0)]
    [Arguments(2, 1, 1)]
    [Arguments(2, 2, 0)]
    public async Task Next_TogglesTheChosenThumb(int current, int pressed, int expected) =>
        await Assert.That(ThumbChoice.Next(current, pressed, 0)).IsEqualTo(expected);
}
