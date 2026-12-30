// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>NumberPadReading</c>.</summary>
public sealed class NumberPadReadingPropertyTests
{
    /// <summary>A reading keeps its parts, and is equal to another with the same parts only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UserChangedAndValue_DecideEquality() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.Bool, Gen.Int[0, 3], Gen.Bool, Gen.Int[0, 3], Drawn.Of),
            static input =>
            {
                var (userChanged, value, otherUserChanged, otherValue) = input;
                var reading = new NumberPadReading<int>(userChanged, value);
                var other = new NumberPadReading<int>(otherUserChanged, otherValue);
                return reading.UserChanged == userChanged
                    && reading.Value == value
                    && (reading == other) == (userChanged == otherUserChanged && value == otherValue);
            })).IsGreaterThan(0);
}
