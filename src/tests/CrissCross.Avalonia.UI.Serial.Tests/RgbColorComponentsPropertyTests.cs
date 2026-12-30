// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
#else
using CrissCross.Avalonia.UI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RgbColorComponents</c>.</summary>
public sealed class RgbColorComponentsPropertyTests
{
    /// <summary>Checks the three parts are kept, and two sets are equal exactly when their parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RedAndGreenAndBlue_DecideEquality() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 1], Gen.Int[0, 1], Gen.Int[0, 1], Gen.Int[0, 1], Drawn.Of).Sample(static (a, b, c, d) =>
        {
            ColorState.RgbColorComponents parts = new(a, b, c);
            ColorState.RgbColorComponents other = new(d, b, c);
            var (one, two, three) = parts;
            var same = a == d;
            var given = Drawn.Of((double)a, (double)b, (double)c);
            return Drawn.Of(parts.Red, parts.Green, parts.Blue) == given
                && Drawn.Of(one, two, three) == given
                && (parts == other) == same && (parts != other) != same && parts.Equals(other) == same && parts.Equals((object)other) == same
                && !parts.Equals(null)
                && (!same || parts.GetHashCode() == other.GetHashCode())
                && parts.ToString().Contains(nameof(parts.Blue), StringComparison.Ordinal);
        })).ThrowsNothing();
}
