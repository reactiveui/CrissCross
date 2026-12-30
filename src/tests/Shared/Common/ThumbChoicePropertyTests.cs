// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="ThumbChoice"/>.</summary>
public sealed class ThumbChoicePropertyTests
{
    /// <summary>A press always ends on the pressed thumb or on no choice, and two presses of a new thumb end on none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Next_EndsOnThePressedThumbOrNone() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 2], Gen.Int[1, 2], Drawn.Of).Sample(static (current, pressed) =>
        {
            var first = ThumbChoice.Next(current, pressed, 0);
            var second = ThumbChoice.Next(first, pressed, 0);
            return first == (current == pressed ? 0 : pressed) && second == (first == pressed ? 0 : pressed);
        })).ThrowsNothing();
}
