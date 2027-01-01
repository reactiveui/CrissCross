// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="BooleanBoxes"/>.</summary>
public sealed class BooleanBoxesTests
{
    /// <summary>Checks each truth value has one object that holds it.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Of_GivesTheSameObjectForTheSameValue(bool value)
    {
        var box = BooleanBoxes.Of(value);

        await Assert.That(box is bool held && held == value).IsTrue();
        await Assert.That(BooleanBoxes.Of(value)).IsSameReferenceAs(box);
        await Assert.That(BooleanBoxes.Of(!value)).IsNotSameReferenceAs(box);
    }
}
